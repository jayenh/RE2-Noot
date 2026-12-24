using IntelOrca.Biohazard;
using IntelOrca.Biohazard.BioRand;
using IntelOrca.Biohazard.BioRand.RE2;
using IntelOrca.Biohazard.Script.Opcodes;
using Xunit;

namespace BioRand.Cli.Tests;

public sealed class NootBossSoundBankTests : IDisposable
{
    private readonly string _root = Directory.CreateTempSubdirectory("nootbossbank-test").FullName;

    public void Dispose() => Directory.Delete(_root, true);

    [Theory]
    [InlineData(Re2EnemyIds.GEmbryo, 20)]
    [InlineData(Re2EnemyIds.GAdult, 21)]
    [InlineData(Re2EnemyIds.Tyrant1, 18)]
    [InlineData(Re2EnemyIds.Birkin1, 24)]
    public void Boss_with_known_bank_gets_it_in_all_rooms(byte type, byte bank)
    {
        foreach (var player in new[] { 0, 1 })
        {
            var opcode = Enemy(type, 33);
            var added = Enemy(type, 9);

            Run(player, noot: false, bosses: true, [opcode], added);

            Assert.Equal(bank, opcode.SoundBank);
            Assert.Equal(bank, added.SoundBank);
        }
    }

    [Theory]
    [InlineData(Re2EnemyIds.Tyrant2)]
    [InlineData(Re2EnemyIds.Tyrant3)]
    [InlineData(Re2EnemyIds.Birkin2)]
    [InlineData(Re2EnemyIds.Birkin3)]
    [InlineData(Re2EnemyIds.Birkin4)]
    [InlineData(Re2EnemyIds.Birkin5)]
    [InlineData(Re2EnemyIds.G5)]
    [InlineData(Re2EnemyIds.G5Tentacle)]
    public void Boss_with_unknown_bank_is_unchanged_and_logged(byte type)
    {
        var opcode = Enemy(type, 33);

        var log = Run(0, noot: false, bosses: true, [opcode]);

        Assert.Equal(33, opcode.SoundBank);
        var name = new Re2EnemyHelper().GetEnemyName(type);
        Assert.Single(log, x => x.Contains($"{new RdtId(0, 0)}: no known sound bank for {name}, keeping bank 33"));
    }

    [Fact]
    public void Muted_bosses_stay_muted_and_are_not_logged()
    {
        var opcodes = Re2EnemyIds.Bosses.Select(x => Enemy(x, 0)).ToArray();

        var log = Run(0, noot: true, bosses: true, opcodes);

        Assert.All(opcodes, x => Assert.Equal(0, x.SoundBank));
        Assert.DoesNotContain(log, x => x.Contains("no known sound bank"));
    }

    [Fact]
    public void Zombies_and_other_creatures_are_not_touched()
    {
        var opcodes = new[]
        {
            Enemy(Re2EnemyIds.ZombieCop, 33),
            Enemy(Re2EnemyIds.ZombieDog, 33),
            Enemy(Re2EnemyIds.LickerRed, 33),
            Enemy(Re2EnemyIds.MarvinBranagh, 33),
        };

        var log = Run(0, noot: false, bosses: true, opcodes);

        Assert.Equal([33, 33, 33, 33], opcodes.Select(x => (int)x.SoundBank));
        Assert.DoesNotContain(log, x => x.Contains("no known sound bank"));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Mode_off_leaves_boss_banks_alone(bool noot)
    {
        var opcodes = Re2EnemyIds.Bosses.Select(x => Enemy(x, 33)).ToArray();

        var log = Run(0, noot, bosses: false, opcodes);

        Assert.All(opcodes, x => Assert.Equal(33, x.SoundBank));
        Assert.DoesNotContain(log, x => x.Contains("no known sound bank"));
    }

    private static SceEmSetOpcode Enemy(byte type, byte bank) => new SceEmSetOpcode { Type = type, SoundBank = bank };

    private string[] Run(int player, bool noot, bool bosses, SceEmSetOpcode[] opcodes, params SceEmSetOpcode[] added)
    {
        var randomiser = new Re2Randomiser(new ReInstallConfig(), null);
        // No skins at all, so only the sound banks can change
        randomiser.DataManager.Dispose();
        using var dataManager = randomiser.DataManager;
        dataManager.AddFileSystem(Path.Combine(_root, "data"));
        Directory.CreateDirectory(Path.Combine(_root, "data", "re2", "emd"));
        Directory.CreateDirectory(Path.Combine(_root, "data", "re2", "pld0"));
        Directory.CreateDirectory(Path.Combine(_root, "data", "re2", "pld1"));
        var rdt = new RandomizedRdt(null!, new RdtId(0, 0)) { Opcodes = opcodes };
        rdt.AdditionalOpcodes.AddRange(added);
        var config = new RandoConfig
        {
            Seed = 1,
            Player = (byte)player,
            NootNootMode = noot,
            NootNootBosses = bosses,
        };
        var logPath = Path.Combine(_root, "log.txt");
        using (var logger = new RandoLogger(new Progress(), logPath))
        {
            var repository = new FileRepository(Path.Combine(_root, "game"), Path.Combine(_root, "mod"));
            randomiser.RandomizeEnemySkins(config, logger, new GameData([rdt]), repository);
        }
        return File.ReadAllLines(logPath);
    }

    private sealed class Progress : IRandoProgress, IDisposable
    {
        public IDisposable BeginTask(int? player, string message) => this;

        public void Dispose()
        {
        }
    }
}
