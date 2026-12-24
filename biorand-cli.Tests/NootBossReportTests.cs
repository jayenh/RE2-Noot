using NootRender;
using Xunit;

namespace IntelOrca.Biohazard.BioRand.Cli.Tests;

public sealed class NootBossReportTests : IDisposable
{
    private static readonly string[] Names = ["Tyrant 1", "G Adult", "Birkin 1", "Birkin 2"];
    private readonly string _root = Directory.CreateTempSubdirectory("boss-report").FullName;

    public void Dispose() => Directory.Delete(_root, true);

    /// <summary>A consistent 4-bit TIM of one palette and one 16-bit word.</summary>
    private static byte[] Tim()
    {
        var stream = new MemoryStream();
        var writer = new BinaryWriter(stream);
        writer.Write(16);
        writer.Write(8);
        writer.Write(12 + 32);
        writer.Write(0);
        writer.Write((ushort)16);
        writer.Write((ushort)1);
        writer.Write(new byte[32]);
        writer.Write(12 + 2);
        writer.Write(0);
        writer.Write((ushort)1);
        writer.Write((ushort)1);
        writer.Write(new byte[2]);
        return stream.ToArray();
    }

    /// <summary>A repository with a good skin for each name.</summary>
    private void Repository()
    {
        var script = "xmas=\"xmas\"\nnoot=\"noot\"\n";
        for (var i = 0; i < Names.Length; i++)
        {
            script += $"fit NootFit \"{Names[i]}\" {0x30 + i:X2} \"{Names[i]}/EM0{0x30 + i:X2}.EMD\"\n";
            foreach (var folder in new[] { Skin(Names[i]), Path.Combine(_root, "xmas", Names[i]) })
            {
                Directory.CreateDirectory(folder);
                File.WriteAllBytes(Path.Combine(folder, $"EM0{0x30 + i:X2}.EMD"), NootEmdStructureTests.Emd());
                File.WriteAllBytes(Path.Combine(folder, $"EM0{0x30 + i:X2}.TIM"), Tim());
            }
        }
        Directory.CreateDirectory(Path.Combine(_root, "tools", "noot"));
        File.WriteAllText(Path.Combine(_root, "tools", "noot", "build-bosses.sh"), script);
        // Not a boss.
        Directory.CreateDirectory(Skin("Moth"));
    }

    private string Skin(string name) => Path.Combine(_root, "noot", $"[NOOT] Pingu {name}");

    [Fact]
    public void Birkin_is_first_then_G_then_Tyrants_with_failures_first_in_each()
    {
        Repository();
        File.Delete(Path.Combine(Skin("Birkin 2"), "EM033.TIM"));

        var results = BossReport.Check(_root);

        Assert.Equal(["Birkin 2", "Birkin 1", "Birkin 3", "G Adult", "Tyrant 1"], results.Select(x => x.Name));
        Assert.Equal([true, false, false, false, false], results.Select(x => x.Failed));
        Assert.True(results[2].Missing);
    }

    [Fact]
    public void Good_skins_exit_with_zero()
    {
        Repository();
        var console = new StringWriter();

        Assert.Equal(0, BossReport.Run(_root, null, console));
        Assert.Contains("Birkin 1: PASS", console.ToString());
    }

    [Fact]
    public void Every_committed_boss_skin_has_no_errors()
    {
        var results = BossReport.Check(NootEmdStructureTests.Repository());

        // Birkin 3 is a known gap.
        Assert.Equal(["Birkin 3"], results.Where(x => x.Missing).Select(x => x.Name));
        Assert.Equal(11, results.Count(x => !x.Missing));
        Assert.Empty(results.SelectMany(x => x.Problems.Where(p => p.IsError).Select(p => p.Message)
            .Concat(x.Differences.Where(d => d.Verdict == Verdict.Error).Select(d => d.Message))
            .Select(message => $"{x.Name}: {message}")));
    }

    [Fact]
    public void The_Markdown_only_clears_the_fitter_when_no_skin_fails()
    {
        Repository();
        var file = Path.Combine(_root, "report.md");

        BossReport.Run(_root, file, TextWriter.Null);
        Assert.Contains("No error points at a fitter bug", File.ReadAllText(file));

        File.Delete(Path.Combine(Skin("Birkin 2"), "EM033.TIM"));
        BossReport.Run(_root, file, TextWriter.Null);
        Assert.DoesNotContain("No error points at a fitter bug", File.ReadAllText(file));
    }

    [Theory]
    [InlineData("EM030.EMD")]
    [InlineData("EM030.TIM")]
    public void A_skin_with_an_error_exits_with_one(string file)
    {
        Repository();
        File.WriteAllBytes(Path.Combine(Skin("Tyrant 1"), file), [0]);
        var console = new StringWriter();

        Assert.Equal(1, BossReport.Run(_root, null, console));
        Assert.Contains("Tyrant 1: FAIL", console.ToString());
        Assert.Contains("  error: " + file, console.ToString());
    }

    [Fact]
    public void A_missing_skin_folder_is_an_error()
    {
        Repository();
        Directory.Delete(Skin("G Adult"), true);

        Assert.True(Assert.Single(BossReport.Check(_root), x => x.Name == "G Adult").Failed);
    }

    [Fact]
    public void The_Markdown_lists_every_skin_and_highlights_unexpected_differences()
    {
        Repository();
        var reference = Path.Combine(_root, "xmas", "Birkin 1", "EM032.EMD");
        var data = File.ReadAllBytes(reference);
        // The bone count of the first skeleton.
        var emr = BitConverter.ToInt32(data, BitConverter.ToInt32(data, 0) + 2 * 4);
        data[emr + 4] = 3;
        File.WriteAllBytes(reference, data);
        var file = Path.Combine(_root, "report.md");

        BossReport.Run(_root, file, TextWriter.Null);
        var markdown = File.ReadAllText(file);

        Assert.StartsWith("# Boss EMD and TIM validation report", markdown);
        Assert.All(Names, x => Assert.Contains($"## {x}: PASS", markdown));
        Assert.Contains("## Birkin 3: NO SKIN", markdown);
        Assert.Contains("- **UNEXPECTED: emr0: bones", markdown);
        Assert.DoesNotContain("Moth", markdown);
        Assert.DoesNotContain(_root, markdown);
    }
}
