using IntelOrca.Biohazard.Model;
using NootFit;
using NootInventory;
using NootRender;
using Xunit;

namespace IntelOrca.Biohazard.BioRand.Cli.Tests;

/// <summary>The fitter's mesh size budget. See docs/noot/mesh-size-budget.md.</summary>
public sealed class NootMeshBudgetTests : IDisposable
{
    private readonly string _out = Directory.CreateTempSubdirectory("nootbudgettest").FullName;

    public void Dispose() => Directory.Delete(_out, true);

    private static string Reference
    {
        get
        {
            var root = new DirectoryInfo(AppContext.BaseDirectory);
            while (!File.Exists(Path.Combine(root.FullName, "biorand.sln")))
                root = root.Parent!;
            return Path.Combine(root.FullName, Inventory.ReferenceDirectory);
        }
    }

    private static string PinguEmd => Path.Combine(Reference, "[XMAS] Pingu", "EM020.EMD");

    private static string Target(string folder, int id) => Directory.EnumerateFiles(Path.Combine(Reference, folder))
        .Single(x => Path.GetFileName(x).Equals($"EM0{id:X2}.EMD", StringComparison.OrdinalIgnoreCase));

    private (int Exit, string Error, string Emd) Fit(string folder, int id, string? budget)
    {
        var directory = Path.Combine(_out, budget ?? "none", $"{id:X2}");
        string[] args = [
            "--pingu", PinguEmd, "--pingu-tim", Path.ChangeExtension(PinguEmd, ".TIM"),
            "--target", Target(folder, id), "--out", directory, "--id", $"{id:X2}"];
        var error = new StringWriter();
        var before = Console.Error;
        Console.SetError(error);
        try
        {
            var exit = FitCommand.Run(budget == null ? args : [.. args, "--budget", budget]);
            return (exit, error.ToString(), Path.Combine(directory, $"EM0{id:X2}.EMD"));
        }
        finally
        {
            Console.SetError(before);
        }
    }

    [Theory]
    [InlineData("[XMAS] Mutant Santa 3", 0x33)] // Birkin 4, which needs the most reduction
    [InlineData("[XMAS] Christmas Tree", 0x2E)] // Ivy, which is not a boss
    public void Budget_is_met_and_the_checks_pass(string folder, int id)
    {
        var (exit, error, emd) = Fit(folder, id, "on");

        Assert.True(exit == 0, error);
        Assert.True(EmdCompare.MeshBytes(emd) <= EmdCompare.MeshBytes(Target(folder, id)));
        Assert.True(EmdCompare.MeshBytes(Fit(folder, id, null).Emd) > EmdCompare.MeshBytes(Target(folder, id)));
        // The same parts, and the same morph data, which the validator checks that they have the vertices for.
        var (old, fitted) = (Fitter.ReadEmd(Target(folder, id)), Fitter.ReadEmd(emd));
        Assert.Equal(old.Md1.NumParts, fitted.Md1.NumParts);
        Assert.Equal(old.GetMorph(0).Data.ToArray(), fitted.GetMorph(0).Data.ToArray());
        Assert.Empty(EmdStructure.Validate(emd));
        var tim = Path.ChangeExtension(PinguEmd, ".TIM");
        var pingu = new TimImage(File.ReadAllBytes(tim), tim);
        Assert.True(UvCoverage.Read(emd, Path.ChangeExtension(emd, ".TIM"), pingu).Passed);
        Assert.Empty(RenderCommand.Render(emd, Path.ChangeExtension(emd, ".TIM")).Score.Failures());
    }

    [Fact]
    public void Detail_is_only_reduced_when_needed()
    {
        const string folder = "[XMAS] Mutant Santa 1";
        var (_, _, full) = Fit(folder, 0x30, "1000000");
        var bytes = EmdCompare.MeshBytes(full)!.Value;

        var (_, _, exact) = Fit(folder, 0x30, $"{bytes}");
        var (_, _, less) = Fit(folder, 0x30, $"{bytes - 1}");

        // A boss already has quads and small spares, so at full detail a budget changes nothing.
        Assert.Equal(File.ReadAllBytes(Fit(folder, 0x30, null).Emd), File.ReadAllBytes(full));
        Assert.Equal(File.ReadAllBytes(full), File.ReadAllBytes(exact));
        Assert.True(EmdCompare.MeshBytes(less) < bytes);
    }

    [Fact]
    public void Impossible_budget_is_an_error_and_writes_nothing()
    {
        var (exit, error, emd) = Fit("[XMAS] Mutant Santa 1", 0x30, "1000");

        Assert.Equal(1, exit);
        Assert.Matches(@"30[/\\]EM030\.EMD: the mesh is \d+ bytes at its least detail, over its budget of 1000 bytes", error);
        Assert.False(File.Exists(emd));
        Assert.False(File.Exists(Path.ChangeExtension(emd, ".TIM")));
    }

    [Fact]
    public void Without_a_budget_an_enemy_is_fitted_as_before()
    {
        const string folder = "[XMAS] Christmas Tree";
        var (_, _, none) = Fit(folder, 0x2E, null);
        var (_, _, off) = Fit(folder, 0x2E, "off");

        Assert.Equal(File.ReadAllBytes(none), File.ReadAllBytes(off));
        Assert.All(Fitter.ReadEmd(none).Md1.ToBuilder().Parts, x => Assert.Empty(x.Quads));
    }

    [Fact]
    public void Committed_Birkin_skins_are_no_bigger_than_their_references()
    {
        var birkins = EmdCompare.Bosses(Reference.Split("Christmas Files")[0])
            .Where(x => Path.GetFileName(Path.GetDirectoryName(x.Skin)!).StartsWith("[NOOT] Pingu Birkin", StringComparison.Ordinal))
            .ToArray();

        // Birkin 3 has no skin; see docs/noot/known-gaps.md.
        Assert.Equal(4, birkins.Length);
        Assert.All(birkins, x =>
        {
            var (skin, reference) = (EmdCompare.MeshBytes(x.Skin), EmdCompare.MeshBytes(x.Reference));
            Assert.True(skin <= reference, $"{x.Skin}: mesh is {skin} bytes, over the reference's {reference}.");
        });
    }

    [Theory]
    [InlineData("build-bosses.sh")]
    [InlineData("build-bosses.ps1")]
    public void Boss_scripts_do_not_fit_Birkin(string script)
    {
        var lines = File.ReadAllLines(Path.Combine(Reference.Split("Christmas Files")[0], "tools", "noot", script));

        Assert.DoesNotContain(lines, x => x.TrimStart().StartsWith("fit ", StringComparison.OrdinalIgnoreCase) && x.Contains("Birkin"));
    }

    [Fact]
    public void Committed_Birkin_skins_are_the_Christmas_meshes()
    {
        var birkins = EmdCompare.Bosses(Reference.Split("Christmas Files")[0])
            .Where(x => Path.GetFileName(Path.GetDirectoryName(x.Skin)!).StartsWith("[NOOT] Pingu Birkin", StringComparison.Ordinal))
            .ToArray();

        Assert.Equal([0x30, 0x31, 0x33, 0x34], birkins.Select(x => x.Id));
        Assert.All(birkins, x =>
        {
            Assert.Equal(File.ReadAllBytes(x.Reference), File.ReadAllBytes(x.Skin));
            Assert.DoesNotContain(EmdStructure.Validate(x.Skin), f => f.Severity == Severity.Error);
        });
    }

    [Fact]
    public void Committed_Alligator_and_Ivy_skins_fit_their_references_and_show_only_pingu()
    {
        var skins = EmdCompare.Creatures(Reference.Split("Christmas Files")[0])
            .Where(x => Path.GetFileName(Path.GetDirectoryName(x.Skin)!) is "[NOOT] Pingu Alligator" or "[NOOT] Pingu Ivy")
            .ToArray();

        // The Alligator, and the green and purple Ivy.
        Assert.Equal(3, skins.Length);
        var path = Path.ChangeExtension(PinguEmd, ".TIM");
        var pingu = new TimImage(File.ReadAllBytes(path), path);
        Assert.All(skins, x =>
        {
            var (skin, reference) = (EmdCompare.MeshBytes(x.Skin), EmdCompare.MeshBytes(x.Reference));
            Assert.True(skin <= reference, $"{x.Skin}: mesh is {skin} bytes, over the reference's {reference}.");
            // The boss UV coverage test does not reach these two folders.
            Assert.True(UvCoverage.Read(x.Skin, Path.ChangeExtension(x.Skin, ".TIM"), pingu).Passed, x.Skin);
        });
    }

    [Theory]
    [InlineData("build-creatures.sh", "Alligator | Ivy) budget=on")]
    [InlineData("build-creatures.ps1", "-in 'Alligator', 'Ivy'")]
    public void Build_scripts_turn_the_budget_on(string script, string rule)
    {
        var text = File.ReadAllText(Path.Combine(Reference.Split("Christmas Files")[0], "tools", "noot", script));

        Assert.Contains(rule, text);
        Assert.Contains("--budget", text);
    }
}
