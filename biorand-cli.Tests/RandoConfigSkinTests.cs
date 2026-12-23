using IntelOrca.Biohazard.BioRand;
using Xunit;

namespace BioRand.Cli.Tests;

public class RandoConfigSkinTests
{
    // Both captured from the code as it was when MaxEnemySkins was 35.
    private const string OldDefault = "R820-0000-XXHH4HZZZMEZ9H0007JZZZZZZZ5ZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZ";
    private const string OldCustom = "R821-0KR3-GX9H4HNANMEZ9H5R87J8MJNG4UC9K49K49K49K49K49K49KJ842K49K49K";

    private static bool[] Flags(int count, Func<int, bool> predicate) =>
        Enumerable.Range(0, count).Select(predicate).ToArray();

    private static RandoConfig CreateCustomConfig() => new()
    {
        Seed = 123456,
        GameVariant = 1,
        RandomDoors = true,
        RandomItems = false,
        RatioAmmo = 9,
        Player0 = 5,
        Player1 = 70,
        EnemyQuantity = 6,
        EnabledWeapons = Flags(15, i => i % 2 == 0),
        EnemyRatios = Enumerable.Range(0, 12).Select(i => (byte)(i % 8)).ToArray(),
        EnabledNPCs = Flags(100, i => i % 3 == 0),
        EnabledBGMs = Flags(20, i => i % 4 == 0),
        EnabledEnemySkins = Flags(35, i => i % 3 == 1 || i == 34),
    };

    [Fact]
    public void OldString_DecodesToSameSettings()
    {
        var expected = CreateCustomConfig();
        var actual = RandoConfig.FromString(OldCustom);

        foreach (var property in typeof(RandoConfig).GetProperties())
        {
            if (property.Name != nameof(RandoConfig.EnabledEnemySkins))
                Assert.Equal(property.GetValue(expected), property.GetValue(actual));
        }
        Assert.Equal(64, actual.EnabledEnemySkins.Length);
        Assert.Equal(expected.EnabledEnemySkins, actual.EnabledEnemySkins.Take(35));
        Assert.DoesNotContain(true, actual.EnabledEnemySkins.Skip(35));
    }

    [Theory]
    [InlineData(OldDefault)]
    [InlineData(OldCustom)]
    public void OldString_ReencodesUnchanged(string code)
    {
        Assert.Equal(code, RandoConfig.FromString(code).ToString());
    }

    [Fact]
    public void Output_IsUnchangedWithoutExtendedSkins()
    {
        Assert.Equal(OldDefault, new RandoConfig().ToString());
        Assert.Equal(OldCustom, CreateCustomConfig().ToString());

        // Same skins, but from a list with more than 35 entries
        var config = CreateCustomConfig();
        config.EnabledEnemySkins = Flags(64, i => i < 35 && config.EnabledEnemySkins[i]);
        Assert.Equal(OldCustom, config.ToString());
    }

    [Fact]
    public void EachSkin_RoundTrips()
    {
        for (var skin = 0; skin < RandoConfig.MaxEnemySkins; skin++)
        {
            var config = CreateCustomConfig();
            config.EnabledEnemySkins = Flags(64, i => i == skin);

            var code = config.ToString();
            var actual = RandoConfig.FromString(code);

            Assert.Equal(config.EnabledEnemySkins, actual.EnabledEnemySkins);
            Assert.Equal(config.EnabledBGMs, actual.EnabledBGMs);
            Assert.Equal(code, actual.ToString());
        }
    }

    [Fact]
    public void AllSkins_RoundTripAsOldStringPlusSuffix()
    {
        var config = new RandoConfig { EnabledEnemySkins = Flags(64, _ => true) };

        var code = config.ToString();

        Assert.StartsWith(OldDefault, code);
        Assert.Equal(OldDefault.Length + 6, code.Length);
        Assert.Equal(config.EnabledEnemySkins, RandoConfig.FromString(code).EnabledEnemySkins);
    }

    [Fact]
    public void ShorterSkinList_LeavesExtendedSkinsDisabled()
    {
        var config = new RandoConfig { EnabledEnemySkins = Flags(40, i => i == 39) };

        var actual = RandoConfig.FromString(config.ToString());

        Assert.Equal(Flags(64, i => i == 39), actual.EnabledEnemySkins);
    }

    [Fact]
    public void StrayTrailingCharacters_AreStillIgnored()
    {
        // e.g. a character typed at the end of the seed box
        Assert.Equal(OldCustom, RandoConfig.FromString(OldCustom + "Z").ToString());
    }
}
