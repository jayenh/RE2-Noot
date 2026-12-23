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
}
