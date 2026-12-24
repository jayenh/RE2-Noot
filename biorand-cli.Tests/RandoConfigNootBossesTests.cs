using IntelOrca.Biohazard.BioRand;
using Xunit;

namespace BioRand.Cli.Tests;

public class RandoConfigNootBossesTests
{
    // All captured from the code as it was before NootNootBosses was added.
    private const string OldDefault = "R820-0000-XXHH4HZZZMEZ9H0007JZZZZZZZ5ZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZ";
    private const string OldCustom = "R821-0KR3-GX9H4HNANMEZ9H5R87J8MJNG4UC9K49K49K49K49K49K49KJ842K49K49K";
    private const string OldAllSkins = OldDefault + "ZZZZZG";
    private const string OldDefaultNoot = OldDefault + "00000H";
    private const string OldCustomNoot = OldCustom + "00000H";
    private const string OldAllSkinsNoot = OldDefault + "ZZZZZZ";

    private static void AssertSameExceptBosses(RandoConfig expected, RandoConfig actual)
    {
        foreach (var property in typeof(RandoConfig).GetProperties())
        {
            if (property.Name != nameof(RandoConfig.NootNootBosses))
                Assert.Equal(property.GetValue(expected), property.GetValue(actual));
        }
    }

    [Fact]
    public void DefaultConfig_IsOffAndEncodesAsBefore()
    {
        var config = new RandoConfig();

        Assert.False(config.NootNootBosses);
        Assert.Equal(OldDefault, config.ToString());
    }

    [Theory]
    [InlineData(OldDefault, false)]
    [InlineData(OldCustom, false)]
    [InlineData(OldAllSkins, false)]
    [InlineData(OldDefaultNoot, true)]
    [InlineData(OldCustomNoot, true)]
    [InlineData(OldAllSkinsNoot, true)]
    public void OldString_DecodesAsOffAndReencodesUnchanged(string code, bool mode)
    {
        var config = RandoConfig.FromString(code);

        Assert.False(config.NootNootBosses);
        Assert.Equal(mode, config.NootNootMode);
        Assert.Equal(code, config.ToString());
    }

    [Fact]
    public void OldCustomNootString_DecodesToSameSettings()
    {
        var config = RandoConfig.FromString(OldCustomNoot);

        Assert.Equal(123456, config.Seed);
        Assert.Equal(1, config.GameVariant);
        Assert.True(config.RandomDoors);
        Assert.False(config.RandomItems);
        Assert.Equal(9, config.RatioAmmo);
        Assert.Equal(5, config.Player0);
        Assert.Equal(70, config.Player1);
        Assert.Equal(6, config.EnemyQuantity);
        Assert.Equal(Enumerable.Range(0, 12).Select(i => (byte)(i % 8)), config.EnemyRatios);
        Assert.Equal(Enumerable.Range(0, 64).Select(i => i < 35 && (i % 3 == 1 || i == 34)), config.EnabledEnemySkins);
    }

    [Theory]
    [InlineData(OldDefault, false, false)]
    [InlineData(OldDefault, false, true)]
    [InlineData(OldDefault, true, false)]
    [InlineData(OldDefault, true, true)]
    [InlineData(OldCustom, false, false)]
    [InlineData(OldCustom, false, true)]
    [InlineData(OldCustom, true, false)]
    [InlineData(OldCustom, true, true)]
    [InlineData(OldAllSkins, false, false)]
    [InlineData(OldAllSkins, false, true)]
    [InlineData(OldAllSkins, true, false)]
    [InlineData(OldAllSkins, true, true)]
    public void EachCombination_RoundTrips(string code, bool mode, bool bosses)
    {
        var expected = RandoConfig.FromString(code);
        expected.NootNootMode = mode;
        expected.NootNootBosses = bosses;

        var newCode = expected.ToString();
        var actual = RandoConfig.FromString(newCode);

        Assert.Equal(mode, actual.NootNootMode);
        Assert.Equal(bosses, actual.NootNootBosses);
        AssertSameExceptBosses(expected, actual);
        Assert.Equal(newCode, actual.ToString());
    }

    [Theory]
    [InlineData(false, OldDefault + "0000001")]
    [InlineData(true, OldDefault + "00000H1")]
    public void Enabled_AddsOneDigitAfterTheBlock(bool mode, string expected)
    {
        var config = new RandoConfig { NootNootMode = mode, NootNootBosses = true };

        Assert.Equal(expected, config.ToString());
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Copies_KeepFlag(bool enabled)
    {
        var config = new RandoConfig { NootNootBosses = enabled };

        Assert.Equal(enabled, config.Clone().NootNootBosses);
        Assert.Equal(enabled, config.WithSeed(123).NootNootBosses);
        Assert.Equal(enabled, config.WithPlayerScenario(1, 1).NootNootBosses);
    }

    [Fact]
    public void StrayTrailingCharacter_IsStillIgnored()
    {
        // e.g. a character typed at the end of the seed box
        Assert.Equal(OldCustomNoot, RandoConfig.FromString(OldCustomNoot + "Z").ToString());
    }
}
