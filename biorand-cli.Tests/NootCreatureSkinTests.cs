using System.Globalization;
using IntelOrca.Biohazard;
using IntelOrca.Biohazard.Model;
using NootRender;
using Xunit;

namespace IntelOrca.Biohazard.BioRand.Cli.Tests;

public class NootCreatureSkinTests
{
    // Dog, crow, lickers, alligator, spiders, cockroach, arms, ivy, vines, moth and maggots.
    private static readonly int[] BatchIds =
        [0x20, 0x21, 0x22, 0x23, 0x24, 0x25, 0x26, 0x29, 0x2D, 0x2E, 0x2F, 0x39, 0x3A, 0x3B];

    public static TheoryData<int> CreatureIds => new(BatchIds.Except(KnownGaps()));

    [Fact]
    public void Known_gaps_are_the_creatures_without_a_reference_model()
    {
        Assert.Equal([0x26, 0x29, 0x32, 0x3B], KnownGaps().Order());
    }

    [Theory]
    [MemberData(nameof(CreatureIds))]
    public void Build_output_has_a_noot_skin_for_the_creature(int id)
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

    [Theory]
    [MemberData(nameof(CreatureIds))]
    public void Creature_skin_passes_the_render_check(int id)
    {
        var emdDirectory = Path.Combine(AppContext.BaseDirectory, "datapacks", "NootEdition", "re2", "emd");
        var emdPath = Assert.Single(Directory.GetDirectories(emdDirectory)
            .Where(x => Path.GetFileName(x).StartsWith("[NOOT]"))
            .Select(x => Path.Combine(x, $"EM0{id:X2}.EMD"))
            .ToArray(), File.Exists);

        var score = RenderCommand.Render(emdPath, Path.ChangeExtension(emdPath, ".TIM")).Score;

        Assert.Empty(score.Failures());
    }

    private static int[] KnownGaps()
    {
        for (var directory = new DirectoryInfo(AppContext.BaseDirectory); directory != null; directory = directory.Parent)
        {
            var path = Path.Combine(directory.FullName, "tools", "noot", "known-gaps.txt");
            if (File.Exists(path))
            {
                return File.ReadAllLines(path)
                    .Where(x => !string.IsNullOrWhiteSpace(x))
                    .Select(x => int.Parse(x.Trim()[2..], NumberStyles.HexNumber))
                    .ToArray();
            }
        }
        throw new FileNotFoundException("tools/noot/known-gaps.txt was not found.");
    }
}
