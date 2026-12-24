using System.Globalization;
using System.Text.Json;
using IntelOrca.Biohazard;
using IntelOrca.Biohazard.Model;
using NootBoss;
using NootFit;
using NootInventory;
using NootRender;
using Xunit;

namespace IntelOrca.Biohazard.BioRand.Cli.Tests;

public class NootBossSkinTests
{
    /// <summary>The creatures from 0x10 to 0x3F that the game uses, according to the inventory.</summary>
    public static TheoryData<int> CreatureIds
    {
        get
        {
            using var json = JsonDocument.Parse(File.ReadAllText(RepoPath("docs", "noot", Report.JsonFileName)));
            var withModel = json.RootElement.GetProperty("enemies").EnumerateArray()
                .Where(x => x.TryGetProperty("model", out var model) && model.ValueKind == JsonValueKind.Object)
                .Select(x => x.GetProperty("id").GetString()!);
            var withoutModel = json.RootElement.GetProperty("noReferenceModel").EnumerateArray()
                .Select(x => x.GetString()!);
            var gaps = File.ReadAllLines(RepoPath("tools", "noot", "known-gaps.txt"))
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .Select(Parse);
            return new(withModel.Concat(withoutModel).Select(Parse)
                .Where(x => x is >= 0x10 and <= 0x3F)
                .Except(gaps));
        }
    }

    [Theory]
    [MemberData(nameof(CreatureIds))]
    public void Build_output_has_a_noot_skin_for_every_creature(int id)
    {
        var emdDirectory = Path.Combine(AppContext.BaseDirectory, "datapacks", "NootEdition", "re2", "emd");
        var emds = Directory.GetDirectories(emdDirectory)
            .Where(x => Path.GetFileName(x).StartsWith("[NOOT]"))
            .Select(x => Path.Combine(x, $"EM0{id:X2}.EMD"))
            .Where(File.Exists)
            .ToArray();

        Assert.NotEmpty(emds);
        foreach (var emdPath in emds)
        {
            var timPath = Path.ChangeExtension(emdPath, ".TIM");
            Assert.NotEqual(0, new FileInfo(emdPath).Length);
            Assert.NotEqual(0, new FileInfo(timPath).Length);

            // The same readers that emdui uses.
            var emd = new EmdFile(BioVersion.Biohazard2, emdPath);
            Assert.Equal(8, emd.NumChunks);
            Assert.NotEmpty(emd.Md1.ToBuilder().Parts);
            // The Birkin uses the Christmas mesh, which has parts with only quads.
            if (id is not (0x30 or 0x31 or 0x33 or 0x34))
                Assert.All(emd.Md1.ToBuilder().Parts, x => Assert.NotEmpty(x.Triangles));

            var tim = new TimFile(timPath);
            Assert.True(tim.Width > 0 && tim.Height > 0);
        }
    }

    [Theory]
    [InlineData("G Embryo", "27")]
    [InlineData("G Adult", "28")]
    [InlineData("Tyrant 1", "2A")]
    [InlineData("Tyrant 2", "2B")]
    [InlineData("Tyrant 3", "2C")]
    // Birkin 1, 2, 4 and 5 are not listed: the Birkin uses the Christmas mesh.
    [InlineData("G5", "36")]
    [InlineData("G5 Tentacle", "37")]
    public void Boss_skin_passes_the_render_check(string name, string id)
    {
        var (emd, tim) = BossSkin(name, id);

        Assert.Empty(RenderCommand.Render(emd, tim).Score.Failures());
    }

    [Fact]
    public void G5_morph_leaves_pingu_whole()
    {
        var (emdPath, timPath) = BossSkin("G5", "36");
        var emd = new EmdFile(BioVersion.Biohazard2, emdPath);
        var morph = new Morph(emd);
        Assert.Equal(5, morph.Count);

        // The 635 vertices that the morph moves belong to part 2, and Pingu uses none of them.
        var part = emd.Md1.ToBuilder().Parts[2];
        Assert.All(part.Triangles, t => Assert.True(Math.Min(t.v0, Math.Min(t.v1, t.v2)) >= 635));
        Assert.All(part.Quads, q => Assert.True(Math.Min(Math.Min(q.v0, q.v1), Math.Min(q.v2, q.v3)) >= 635));

        var results = Enumerable.Range(0, morph.Count)
            .Select(set => RenderCommand.RenderMorph(emdPath, timPath, 2, set))
            .ToArray();
        Assert.All(results, x => Assert.Empty(x.Score.Failures()));
        Assert.Equal(morph.Count, results.Select(x => x.Frame).Distinct().Count());
    }

    private static (string Emd, string Tim) BossSkin(string name, string id)
    {
        var path = Path.Combine(AppContext.BaseDirectory, "datapacks", "NootEdition", "re2", "emd",
            $"[NOOT] Pingu {name}", $"EM0{id}");
        return (path + ".EMD", path + ".TIM");
    }

    [Fact]
    public void G5_keeps_room_for_its_morph_vertices_within_the_limits()
    {
        var xmas = RepoPath("Christmas Files", "DATAPACKS", "XmasEdition", "data", "re2", "emd");
        var target = Path.Combine(xmas, "[XMAS] Mutant Santa 5", "em036.EMD");
        var output = Directory.CreateTempSubdirectory("nootboss-test").FullName;
        try
        {
            Assert.Equal(0, MorphFit.Run([
                "--pingu", Path.Combine(xmas, "[XMAS] Pingu", "EM020.EMD"),
                "--pingu-tim", Path.Combine(xmas, "[XMAS] Pingu", "EM020.TIM"),
                "--target", target,
                "--out", output,
                "--id", "36"]));

            var before = new EmdFile(BioVersion.Biohazard2, target).Md1.ToBuilder().Parts;
            var after = new EmdFile(BioVersion.Biohazard2, Path.Combine(output, "EM036.EMD")).Md1.ToBuilder();
            Fitter.CheckLimits(after);
            Assert.Equal(before.Count, after.Parts.Count);

            // Part 2 is the one that morphs: its first vertices are overwritten, so Pingu follows them.
            var reserved = before[2].Positions.Count;
            Assert.NotEmpty(after.Parts[2].Triangles);
            Assert.All(after.Parts[2].Triangles,
                t => Assert.True(Math.Min(t.v0, Math.Min(t.v1, t.v2)) >= reserved));
            Assert.All(after.Parts[0].Triangles,
                t => Assert.True(Math.Min(t.v0, Math.Min(t.v1, t.v2)) >= before[0].Positions.Count));
        }
        finally
        {
            Directory.Delete(output, true);
        }
    }

    private static int Parse(string id) => int.Parse(id.Trim()[2..], NumberStyles.HexNumber);

    private static string RepoPath(params string[] parts)
    {
        var root = new DirectoryInfo(AppContext.BaseDirectory);
        while (!File.Exists(Path.Combine(root.FullName, "biorand.sln")))
            root = root.Parent!;
        return Path.Combine([root.FullName, .. parts]);
    }
}
