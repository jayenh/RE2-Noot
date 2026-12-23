using System.Globalization;
using System.Text.Json;
using IntelOrca.Biohazard;
using IntelOrca.Biohazard.Model;
using NootBoss;
using NootFit;
using NootInventory;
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
            Assert.All(emd.Md1.ToBuilder().Parts, x => Assert.NotEmpty(x.Triangles));

            var tim = new TimFile(timPath);
            Assert.True(tim.Width > 0 && tim.Height > 0);
        }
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
