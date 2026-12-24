using IntelOrca.Biohazard;
using IntelOrca.Biohazard.BioRand;
using IntelOrca.Biohazard.BioRand.RE2;
using IntelOrca.Biohazard.Script.Opcodes;
using Xunit;

namespace BioRand.Cli.Tests;

public sealed class NootZombieSoundBankTests : IDisposable
{
    private readonly string _root = Directory.CreateTempSubdirectory("nootbank-test").FullName;

    public void Dispose() => Directory.Delete(_root, true);

    [Theory]
    [InlineData(0x10, 9)] // Cop
    [InlineData(0x11, 1)] // Brad
    [InlineData(0x12, 9)] // Guy 1
    [InlineData(0x13, 45)] // Girl
    [InlineData(0x15, 47)] // Test subject
    [InlineData(0x16, 47)] // Scientist
    [InlineData(0x17, 46)] // Naked
    [InlineData(0x18, 9)] // Guy 2
    [InlineData(0x1E, 9)] // Guy 3
    [InlineData(0x1F, 9)] // Random
    public void Noot_mode_gives_every_zombie_its_zombie_bank(byte type, byte bank)
    {
        foreach (var player in new[] { 0, 1 })
        {
            var opcodes = new[] { Enemy(type, 5), Enemy(type, 33), Enemy(type, bank) };
            var added = Enemy(type, 5);

            Run(player, noot: true, randomSkins: false, opcodes, added);

            Assert.All(opcodes.Append(added), x => Assert.Equal(bank, x.SoundBank));
        }
    }

    [Fact]
    public void Noot_mode_keeps_muted_zombies_and_non_zombies()
    {
        var muted = Enemy(Re2EnemyIds.ZombieCop, 0);
        var others = new[]
        {
            Enemy(Re2EnemyIds.ZombieDog, 12),
            Enemy(Re2EnemyIds.LickerRed, 51),
            Enemy(Re2EnemyIds.ZombieArms, 17),
            Enemy(Re2EnemyIds.MarvinBranagh, 33),
        };

        Run(0, noot: true, randomSkins: false, others.Append(muted).ToArray());

        Assert.Equal(0, muted.SoundBank);
        Assert.Equal([12, 51, 17, 33], others.Select(x => (int)x.SoundBank));
    }

    [Theory]
    [InlineData(false, 5)]
    // Random skins already move bank 5 to bank 9
    [InlineData(true, 9)]
    public void Mode_off_leaves_banks_alone(bool randomSkins, int bank5)
    {
        var opcodes = new[]
        {
            Enemy(Re2EnemyIds.ZombieCop, 5),
            Enemy(Re2EnemyIds.ZombieBrad, 33),
            Enemy(Re2EnemyIds.ZombieGirl, 0),
            Enemy(Re2EnemyIds.ZombieDog, 12),
        };

        Run(0, noot: false, randomSkins, opcodes);

        Assert.Equal([bank5, 33, 0, 12], opcodes.Select(x => (int)x.SoundBank));
    }

    private static SceEmSetOpcode Enemy(byte type, byte bank) => new SceEmSetOpcode { Type = type, SoundBank = bank };

    private void Run(int player, bool noot, bool randomSkins, SceEmSetOpcode[] opcodes, params SceEmSetOpcode[] added)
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
            NootNootBosses = true,
            RandomEnemySkins = randomSkins,
        };
        using var logger = new RandoLogger(new Progress(), Path.Combine(_root, "log.txt"));
        var repository = new FileRepository(Path.Combine(_root, "game"), Path.Combine(_root, "mod"));
        randomiser.RandomizeEnemySkins(config, logger, new GameData([rdt]), repository);
    }

    private sealed class Progress : IRandoProgress, IDisposable
    {
        public IDisposable BeginTask(int? player, string message) => this;

        public void Dispose()
        {
        }
    }
}
