using IntelOrca.Biohazard;
using IntelOrca.Biohazard.BioRand;
using IntelOrca.Biohazard.BioRand.RE2;
using Xunit;

namespace BioRand.Cli.Tests;

public sealed class NootBradSoundTests : IDisposable
{
    private const byte Brad = 0x11;

    private readonly string _root = Directory.CreateTempSubdirectory("nootbrad-test").FullName;

    public void Dispose() => Directory.Delete(_root, true);

    [Fact]
    public void Brad_has_a_sap_only_in_noot_mode()
    {
        var helper = new Re2EnemyHelper();

        Assert.Equal(37, helper.GetNootSapNumber(Brad, true));
        Assert.Equal(0, helper.GetNootSapNumber(Brad, false));
        Assert.Equal(0, helper.GetEnemySapNumber(Brad));
        Assert.Equal(50, helper.GetNootSapNumber(0x10, true));
    }

    [Theory]
    [InlineData(0x10)]
    [InlineData(Brad)]
    public void Brad_gets_zombie_skin_sounds_with_or_without_his_model(int modelId)
    {
        WriteSkin("[NOOT] Pingu Zombie", modelId, ("enemy50_0", 100), ("enemy50_2", 200));
        WriteSap(37, 4);
        WriteSap(50, 3);

        var log = Run(noot: true);

        Assert.Equal([100, 0, 200, 0], SampleSizes(37));
        Assert.Contains("Setting Brad's sounds from [NOOT] Pingu Zombie", log);
    }

    [Fact]
    public void Slots_beyond_the_sap_are_skipped_and_logged_once()
    {
        WriteSkin("[NOOT] Pingu Zombie", 0x10, ("enemy50_1", 100), ("enemy50_3", 200), ("enemy50_4", 200));
        WriteSap(37, 4);
        WriteSap(50, 3);

        var log = Run(noot: true);

        Assert.Equal([0, 100, 0], SampleSizes(50));
        Assert.Equal([0, 100, 0, 200], SampleSizes(37));
        Assert.Single(log, x => x == "Skipping sounds beyond the 3 slots of enemy50.sap");
        Assert.Single(log, x => x == "Skipping sounds beyond the 4 slots of enemy37.sap");
    }

    [Fact]
    public void Writes_inside_the_range_are_unchanged()
    {
        WriteSkin("[AAA] Zombie", 0x10, ("enemy50_1", 100));
        WriteSap(50, 3);

        Run(noot: false);

        var expected = new MemoryStream();
        expected.Write(BitConverter.GetBytes(1UL));
        expected.Write(Wav(0));
        var builder = new WaveformBuilder();
        builder.Append("a.wav", new MemoryStream(Wav(100)));
        expected.Write(builder.ToArray(null));
        expected.Write(Wav(0));
        Assert.Equal(expected.ToArray(), File.ReadAllBytes(ModSap(50)));
    }

    [Fact]
    public void Mode_off_leaves_brads_sap_alone()
    {
        WriteSkin("[NOOT] Pingu Zombie", 0x10, ("enemy50_0", 100));
        WriteSap(37, 4);
        WriteSap(50, 3);

        Run(noot: false);

        Assert.False(File.Exists(ModSap(37)));
    }

    [Fact]
    public void Mode_off_noot_skin_with_brads_sounds_does_not_write_his_sap()
    {
        // No enemy37.sap in the game, so writing it would fail
        WriteSkin("[NOOT] Pingu Zombie", Brad, ("enemy37_0", 100), ("enemy50_0", 100));
        WriteSap(50, 3);

        Run(noot: false);

        Assert.False(File.Exists(ModSap(37)));
        Assert.Equal([100, 0, 0], SampleSizes(50));
    }

    [Fact]
    public void A_missing_brad_sap_is_skipped()
    {
        WriteSkin("[NOOT] Pingu Zombie", 0x10, ("enemy50_0", 100));
        WriteSap(50, 3);

        var log = Run(noot: true);

        Assert.Contains("Skipping Brad's sounds, common/sound/enemy/enemy37.sap not found", log);
        Assert.Equal([100, 0, 0], SampleSizes(50));
    }

    [Theory]
    [InlineData("[AAA] Birkin", false, 19)]
    [InlineData("[NOOT] Pingu Birkin", true, 20)]
    public void Boss_sap_numbers_only_apply_to_noot_skins(string name, bool noot, int written)
    {
        // Birkin 2 is guessed to use enemy20. Other skins still write the first sap they have.
        WriteSkin(name, 0x31, ("enemy19_0", 100), ("enemy20_0", 100));
        WriteSap(19, 1);
        WriteSap(20, 1);

        Run(noot);

        Assert.True(File.Exists(ModSap(written)));
        Assert.False(File.Exists(ModSap(written == 19 ? 20 : 19)));
    }

    private string ModSap(int number) => Path.Combine(_root, "mod", "common", "sound", "enemy", $"enemy{number:00}.sap");

    private int[] SampleSizes(int number) => new SapFile(ModSap(number)).WavFiles
        .Select(x => x.Length - Wav(0).Length)
        .ToArray();

    private void WriteSkin(string name, int id, params (string Name, int Size)[] sounds)
    {
        var directory = Directory.CreateDirectory(Path.Combine(_root, "data", "re2", "emd", name)).FullName;
        File.WriteAllText(Path.Combine(directory, $"EM0{id:X2}.EMD"), name);
        File.WriteAllText(Path.Combine(directory, $"EM0{id:X2}.TIM"), name);
        foreach (var sound in sounds)
            File.WriteAllBytes(Path.Combine(directory, $"{sound.Name}.wav"), Wav(sound.Size));
    }

    private void WriteSap(int number, int slots)
    {
        var directory = Directory.CreateDirectory(Path.Combine(_root, "game", "common", "sound", "enemy")).FullName;
        var sap = BitConverter.GetBytes(1UL).Concat(Enumerable.Repeat(Wav(0), slots).SelectMany(x => x));
        File.WriteAllBytes(Path.Combine(directory, $"enemy{number:00}.sap"), sap.ToArray());
    }

    private static byte[] Wav(int size)
    {
        var wav = new MemoryStream();
        var writer = new BinaryWriter(wav);
        writer.Write("RIFF"u8);
        writer.Write(36 + size);
        writer.Write("WAVEfmt "u8);
        writer.Write(16);
        writer.Write((short)1);
        writer.Write((short)1);
        writer.Write(22050);
        writer.Write(44100);
        writer.Write((short)2);
        writer.Write((short)16);
        writer.Write("data"u8);
        writer.Write(size);
        writer.Write(new byte[size]);
        return wav.ToArray();
    }

    private string[] Run(bool noot)
    {
        var randomiser = new Re2Randomiser(new ReInstallConfig(), null);
        // Drop the built-in datapacks so only the made-up skins are seen.
        randomiser.DataManager.Dispose();
        using var dataManager = randomiser.DataManager;
        dataManager.AddFileSystem(Path.Combine(_root, "data"));
        Directory.CreateDirectory(Path.Combine(_root, "data", "re2", "pld0"));
        Directory.CreateDirectory(Path.Combine(_root, "data", "re2", "pld1"));
        var config = new RandoConfig
        {
            Seed = 1,
            NootNootMode = noot,
            RandomEnemySkins = true,
            // The first is Original, which is left out so the made-up skin is always used
            EnabledEnemySkins = Enumerable.Range(0, RandoConfig.MaxEnemySkins).Select(x => x != 0).ToArray()
        };
        var logPath = Path.Combine(_root, "log.txt");
        using (var logger = new RandoLogger(new Progress(), logPath))
        {
            var repository = new FileRepository(Path.Combine(_root, "game"), Path.Combine(_root, "mod"));
            randomiser.RandomizeEnemySkins(config, logger, new GameData([]), repository);
        }
        return File.ReadAllLines(logPath).Select(x => x.Trim()).ToArray();
    }

    private sealed class Progress : IRandoProgress, IDisposable
    {
        public IDisposable BeginTask(int? player, string message) => this;

        public void Dispose()
        {
        }
    }
}
