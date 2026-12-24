using IntelOrca.Biohazard.BioRand;
using Xunit;

namespace BioRand.Cli.Tests;

public class RandoConfigXmasOnlyRandomPlayerTests
{
    // All captured from the code as it was before XmasOnlyRandomPlayer was added.
    private const string OldDefault = "R820-0000-XXHH4HZZZMEZ9H0007JZZZZZZZ5ZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZ";
    private const string OldCustom = "R821-0KR3-GX9H4HNANMEZ9H5R87J8MJNG4UC9K49K49K49K49K49K49KJ842K49K49K";

    [Fact]
    public void DefaultConfig_IsOffAndEncodesAsBefore()
    {
        var config = new RandoConfig();

        Assert.False(config.XmasOnlyRandomPlayer);
        Assert.Equal(OldDefault, config.ToString());
    }

    [Theory]
    [InlineData(OldDefault, false, false)]
    [InlineData(OldCustom, false, false)]
    [InlineData(OldDefault + "00000H", true, false)]
    [InlineData(OldCustom + "00000H", true, false)]
    [InlineData(OldDefault + "0000001", false, true)]
    [InlineData(OldDefault + "00000H1", true, true)]
    public void OldString_DecodesAsOffAndReencodesUnchanged(string code, bool mode, bool bosses)
    {
        var config = RandoConfig.FromString(code);

        Assert.False(config.XmasOnlyRandomPlayer);
        Assert.Equal(mode, config.NootNootMode);
        Assert.Equal(bosses, config.NootNootBosses);
        Assert.Equal(code, config.ToString());
    }

    [Theory]
    [InlineData(OldDefault)]
    [InlineData(OldCustom)]
    public void EachCombination_RoundTrips(string code)
    {
        foreach (var xmas in new[] { false, true })
        foreach (var mode in new[] { false, true })
        foreach (var bosses in new[] { false, true })
        {
            var expected = RandoConfig.FromString(code);
            expected.XmasOnlyRandomPlayer = xmas;
            expected.NootNootMode = mode;
            expected.NootNootBosses = bosses;

            var newCode = expected.ToString();
            var actual = RandoConfig.FromString(newCode);

            foreach (var property in typeof(RandoConfig).GetProperties())
                Assert.Equal(property.GetValue(expected), property.GetValue(actual));
            Assert.Equal(newCode, actual.ToString());
        }
    }

    [Theory]
    [InlineData(false, false, "00000001")]
    [InlineData(true, false, "00000H01")]
    [InlineData(false, true, "00000011")]
    [InlineData(true, true, "00000H11")]
    public void Enabled_AddsDigitAfterTheBossesDigit(bool mode, bool bosses, string suffix)
    {
        var config = new RandoConfig
        {
            NootNootMode = mode,
            NootNootBosses = bosses,
            XmasOnlyRandomPlayer = true
        };

        // The block is six digits, followed by the bosses digit and the new one
        Assert.Equal(OldDefault + suffix, config.ToString());
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Copies_KeepFlag(bool enabled)
    {
        var config = new RandoConfig { XmasOnlyRandomPlayer = enabled };

        Assert.Equal(enabled, config.Clone().XmasOnlyRandomPlayer);
        Assert.Equal(enabled, config.WithSeed(123).XmasOnlyRandomPlayer);
        Assert.Equal(enabled, config.WithPlayerScenario(1, 1).XmasOnlyRandomPlayer);
    }
}
