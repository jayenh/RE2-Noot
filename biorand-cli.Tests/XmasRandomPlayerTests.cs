using IntelOrca.Biohazard;
using IntelOrca.Biohazard.BioRand;
using IntelOrca.Biohazard.BioRand.RE2;
using Xunit;

namespace BioRand.Cli.Tests;

public sealed class XmasRandomPlayerTests : IDisposable
{
    private static readonly string[] Mixed = ["Ada", "Leon [XMAS]", "[XMAS] Chris", "[XMAS] Santa", "[xmas] Elf", "[ZZZ] Other"];
    private static readonly string[] NoXmas = ["Ada", "Claire", "Leon"];

    private readonly string _root = Directory.CreateTempSubdirectory("xmasplayer-test").FullName;

    public void Dispose() => Directory.Delete(_root, true);

    [Fact]
    public void Flag_on_only_picks_xmas_names()
    {
        var picked = Enumerable.Range(0, 100)
            .Select(seed => PreGenerate(new FakeRandomiser(Mixed, Mixed), xmas: true, seed))
            .SelectMany(x => new[] { Mixed[x.Player0 - 1], Mixed[x.Player1 - 1] })
            .Distinct()
            .Order(StringComparer.Ordinal);

        Assert.Equal(["[XMAS] Chris", "[XMAS] Santa"], picked);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Full_list_is_used_when_flag_is_off_or_there_are_no_xmas_names(bool xmas)
    {
        var names = xmas ? NoXmas : Mixed;
        for (var seed = 0; seed < 20; seed++)
        {
            var config = PreGenerate(new FakeRandomiser(names, names), xmas, seed);

            // The same RNG calls as before the flag existed.
            var rng = new Rng(seed);
            Assert.Equal(1 + rng.Next(0, names.Length), config.Player0);
            Assert.Equal(1 + rng.Next(0, names.Length), config.Player1);
        }
    }

    [Fact]
    public void Flag_off_leaves_the_candidate_list_unchanged()
    {
        Assert.Same(Mixed, BaseRandomiser.FilterPlayerCandidates(Mixed, false));
    }

    [Fact]
    public void Chosen_characters_are_not_changed()
    {
        var config = new RandoConfig { ChangePlayer = true, XmasOnlyRandomPlayer = true, Player0 = 1, Player1 = 2 };

        new FakeRandomiser(Mixed, Mixed).PreGenerate(config);

        Assert.Equal(1, config.Player0);
        Assert.Equal(2, config.Player1);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    public void Fallback_is_written_to_the_generation_log(int slot)
    {
        var randomiser = slot == 0
            ? new FakeRandomiser(NoXmas, Mixed)
            : new FakeRandomiser(Mixed, NoXmas);
        using var dataManager = randomiser.DataManager;
        var config = PreGenerate(randomiser, xmas: true, seed: 1);
        var mod = Path.Combine(_root, "mod");
        Directory.CreateDirectory(mod);

        config.RandomDoors = false;
        config.RandomItems = false;
        config.RandomNPCs = false;
        config.RandomCutscenes = false;
        config.RandomEvents = false;
        config.RandomEnemies = false;
        randomiser.GenerateRdts(config, new Progress(), new FileRepository(Path.Combine(_root, "game"), mod));

        var log = File.ReadAllLines(Path.Combine(mod, "log_pl0.txt"))
            .Select(x => x.Trim())
            .Where(x => x.StartsWith("No [XMAS]"));
        Assert.Equal([$"No [XMAS] characters for Player{slot}, choosing from all characters"], log);
    }

    private static RandoConfig PreGenerate(FakeRandomiser randomiser, bool xmas, int seed)
    {
        var config = new RandoConfig { Seed = seed, ChangePlayer = true, XmasOnlyRandomPlayer = xmas };
        randomiser.PreGenerate(config);
        return config;
    }

    private sealed class FakeRandomiser(string[] player0, string[] player1)
        : Re2Randomiser(new ReInstallConfig(), null)
    {
        public override string[] GetPlayerCharacters(int index) => index == 0 ? player0 : player1;

        // There are no game files to copy a player from.
        internal override string[] ChangePlayerCharacters(RandoConfig config, RandoLogger logger, GameData gameData, FileRepository fileRepository) => [];
    }

    private sealed class Progress : IRandoProgress
    {
        public IDisposable BeginTask(int? player, string message) => new MemoryStream();
    }
}
