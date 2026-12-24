using IntelOrca.Biohazard;
using IntelOrca.Biohazard.Model;
using NootRender;
using Xunit;

namespace IntelOrca.Biohazard.BioRand.Cli.Tests;

public class NootZombieSkinTests
{
    public static TheoryData<int> ZombieIds => new(Enumerable.Range(0x10, 0x10));

    [Theory]
    [MemberData(nameof(ZombieIds))]
    public void Build_output_has_a_noot_skin_for_the_zombie(int id)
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

            Assert.Empty(RenderCommand.Render(emdPath, timPath).Score.Failures());
        }
    }
}
