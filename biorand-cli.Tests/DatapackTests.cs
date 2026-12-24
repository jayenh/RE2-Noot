using System.Buffers.Binary;
using IntelOrca.Biohazard;
using IntelOrca.Biohazard.BioRand;
using IntelOrca.Biohazard.BioRand.RE2;
using Xunit;
using Xunit.Abstractions;

namespace BioRand.Cli.Tests;

public class DatapackTests(ITestOutputHelper output)
{
    [Fact]
    public void BakedDatapacksProvidePinguSkin()
    {
        // Loads <output>/datapacks the same way the app does.
        var randomiser = new Re2Randomiser(new ReInstallConfig(), null);
        using var dataManager = randomiser.DataManager;

        var skins = dataManager.GetDirectories(BioVersion.Biohazard2, "emd");
        Assert.Contains("[XMAS] Pingu", skins);

        var files = dataManager.GetFiles(BioVersion.Biohazard2, "emd/[XMAS] Pingu");
        Assert.Contains("EM020.EMD", files);
        Assert.Contains("EM020.TIM", files);

        // Informational only: the base data/re2/emd is not in the repository.
        output.WriteLine($"RE2 skin count: {randomiser.GetEnemySkins().Length}");
        output.WriteLine($"RandoConfig.MaxEnemySkins: {RandoConfig.MaxEnemySkins}");
    }

    [Theory]
    [InlineData(BioVersion.Biohazard1, "bg.png")]
    [InlineData(BioVersion.Biohazard2, "bg.png")]
    [InlineData(BioVersion.Biohazard2, "credits/common/data/title_bg.png")]
    [InlineData(BioVersion.Biohazard2, "credits/common/data/open14.png")]
    public void NootTitlePicturesWinOverOtherDatapacks(BioVersion version, string path)
    {
        var randomiser = new Re2Randomiser(new ReInstallConfig(), null);
        using var dataManager = randomiser.DataManager;

        var game = version == BioVersion.Biohazard1 ? "re1" : "re2";
        var expected = File.ReadAllBytes(
            Path.Combine(AppContext.BaseDirectory, "datapacks", "NootEdition", game, path));
        Assert.Equal(expected, dataManager.GetData(version, path));

        // PNG header: the title screens are always 320x240.
        Assert.Equal(320, BinaryPrimitives.ReadInt32BigEndian(expected.AsSpan(16)));
        Assert.Equal(240, BinaryPrimitives.ReadInt32BigEndian(expected.AsSpan(20)));
    }
}
