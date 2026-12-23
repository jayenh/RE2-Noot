using IntelOrca.Biohazard.BioRand;
using Xunit;

namespace BioRand.Cli.Tests;

public class RandoConfigNootTests
{
    // All captured from the code as it was before NootNootMode was added.
    private const string OldDefault = "R820-0000-XXHH4HZZZMEZ9H0007JZZZZZZZ5ZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZ";
    private const string OldCustom = "R821-0KR3-GX9H4HNANMEZ9H5R87J8MJNG4UC9K49K49K49K49K49K49KJ842K49K49K";
    private const string OldAllSkins = OldDefault + "ZZZZZG";

    private static void AssertSameExceptNoot(RandoConfig expected, RandoConfig actual)
    {
        foreach (var property in typeof(RandoConfig).GetProperties())
        {
            if (property.Name != nameof(RandoConfig.NootNootMode))
                Assert.Equal(property.GetValue(expected), property.GetValue(actual));
        }
    }

    [Fact]
    public void DefaultConfig_IsOffAndEncodesAsBefore()
    {
        var config = new RandoConfig();

        Assert.False(config.NootNootMode);
        Assert.Equal(OldDefault, config.ToString());
    }

    [Theory]
    [InlineData(OldDefault)]
    [InlineData(OldCustom)]
    [InlineData(OldAllSkins)]
    public void OldString_DecodesAsOffAndReencodesUnchanged(string code)
    {
        var config = RandoConfig.FromString(code);

        Assert.False(config.NootNootMode);
        Assert.Equal(code, config.ToString());
    }

    [Theory]
    [InlineData(OldDefault)]
    [InlineData(OldCustom)]
    [InlineData(OldAllSkins)]
    public void Enabled_RoundTripsWithoutChangingOtherSettings(string code)
    {
        var config = RandoConfig.FromString(code);
        config.NootNootMode = true;

        var newCode = config.ToString();
        var actual = RandoConfig.FromString(newCode);

        Assert.NotEqual(code, newCode);
        Assert.True(actual.NootNootMode);
        AssertSameExceptNoot(RandoConfig.FromString(code), actual);
        Assert.Equal(newCode, actual.ToString());
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Copies_KeepFlag(bool enabled)
    {
        var config = new RandoConfig { NootNootMode = enabled };

        Assert.Equal(enabled, config.Clone().NootNootMode);
        Assert.Equal(enabled, config.WithSeed(123).NootNootMode);
        Assert.Equal(enabled, config.WithPlayerScenario(1, 1).NootNootMode);
    }
}
