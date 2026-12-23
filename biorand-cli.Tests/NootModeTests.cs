using System.Globalization;
using System.Text;
using System.Text.Json;
using IntelOrca.Biohazard;
using IntelOrca.Biohazard.BioRand;
using IntelOrca.Biohazard.BioRand.RE2;
using Xunit;

namespace BioRand.Cli.Tests;

public sealed class NootModeTests : IDisposable
{
    private readonly string _root = Directory.CreateTempSubdirectory("nootmode-test").FullName;

    public void Dispose() => Directory.Delete(_root, true);

    // Captured from the code as it was before Noot mode changed skin selection.
    public static TheoryData<int, string> SelectionsBeforeNootMode => new()
    {
        {
            1,
            "026 to Original; 020 to Original; 012 to Kendo; 051 to Santa; 011 to Original; 010 to [AAA] One; 04B to Leon; 050 to Original"
        },
        {
            23,
            "050 to Kendo; 010 to Santa; 051 to Leon; 011 to Original; 020 to [NOOT] Pingu Dog; 04B to [AAA] Two; 012 to [NOOT] Pingu Zombie; 026 to Original"
        },
        {
            29,
            "026 to [AAA] One; 012 to Santa; 011 to [NOOT] Pingu Zombie; 020 to [AAA] Two; 051 to Leon; 050 to Original; 010 to [AAA] Two; 04B to Kendo"
        },
    };

    [Theory]
    [MemberData(nameof(SelectionsBeforeNootMode))]
    public void Mode_off_selects_the_same_skins_as_before(int seed, string expected)
    {
        var actual = Run(noot: false, randomSkins: true, seed);

        Assert.Equal(expected.Split("; ").Select(x => $"Setting EM{x}"), actual);
    }

    [Theory]
    [MemberData(nameof(SelectionsBeforeNootMode))]
    public void Mode_on_leaves_story_characters_as_they_were(int seed, string before)
    {
        var expected = before.Split("; ").Select(x => $"Setting EM{x}").Where(x => !IsCreature(x));

        var actual = Run(noot: true, randomSkins: true, seed);

        Assert.Equal(expected, actual.Where(x => !IsCreature(x)));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void Mode_on_gives_every_covered_creature_a_noot_skin(bool randomSkins)
    {
        for (var seed = 0; seed < 10; seed++)
        {
            var creatures = Run(noot: true, randomSkins, seed).Where(IsCreature).Order().ToArray();

            // 0x26 is only in other skins, so with no [NOOT] skin it keeps its normal look.
            string[] expected =
            [
                "Setting EM010 to [NOOT] Pingu Zombie",
                "Setting EM011 to [NOOT] Pingu Zombie",
                "Setting EM012 to [NOOT] Pingu Zombie",
                "Setting EM020 to [NOOT] Pingu Dog",
                .. randomSkins ? ["Setting EM026 to Original"] : Array.Empty<string>()
            ];
            Assert.Equal(expected, creatures);
        }
    }

    [Fact]
    public void Mode_on_without_random_skins_leaves_story_characters_alone()
    {
        Assert.All(Run(noot: true, randomSkins: false), x => Assert.True(IsCreature(x)));
    }

    [Fact]
    public void Every_creature_the_game_uses_has_a_noot_skin_or_is_a_known_gap()
    {
        var randomiser = new Re2Randomiser(new ReInstallConfig(), null);
        using var dataManager = randomiser.DataManager;
        var covered = randomiser.GetEnemySkins()
            .Where(x => x.FileName.StartsWith("[NOOT]"))
            .SelectMany(x => x.EnemyIds)
            .Select(x => (int)x)
            .ToArray();

        Assert.Empty(CreaturesTheGameUses().Except(covered).Except(KnownGaps()));
    }

    [Fact]
    public void Mode_on_with_the_shipped_skins_uses_noot_models_and_sounds()
    {
        var game = Path.Combine(_root, "game");
        var sounds = Directory.CreateDirectory(Path.Combine(game, "common", "sound", "enemy")).FullName;
        var silence = SilentSap();
        for (var i = 0; i < 100; i++)
            File.WriteAllBytes(Path.Combine(sounds, $"enemy{i:00}.sap"), silence);
        var randomiser = new Re2Randomiser(new ReInstallConfig(), null);
        using var dataManager = randomiser.DataManager;
        var config = new RandoConfig
        {
            Seed = 1,
            NootNootMode = true,
            EnabledEnemySkins = Enumerable.Repeat(true, RandoConfig.MaxEnemySkins).ToArray()
        };
        var mod = Path.Combine(_root, "mod");
        var logPath = Path.Combine(_root, "log.txt");

        using (var logger = new RandoLogger(new Progress(), logPath))
            randomiser.RandomizeEnemySkins(config, logger, new GameData([]), new FileRepository(game, mod));

        var log = File.ReadAllLines(logPath).Select(x => x.Trim()).ToArray();
        foreach (var id in CreaturesTheGameUses().Except(KnownGaps()))
            Assert.Single(log, x => x.StartsWith($"Setting EM0{id:X2} to [NOOT] "));

        var soundLines = log.Where(x => x.StartsWith("Setting enemy06.sap#")).ToArray();
        Assert.NotEmpty(soundLines);
        Assert.All(soundLines, x => Assert.Contains("[NOOT] Pingu Quadruped", x));
        Assert.NotEqual(silence, File.ReadAllBytes(Path.Combine(mod, "common", "sound", "enemy", "enemy06.sap")));
    }

    private static int[] CreaturesTheGameUses()
    {
        using var json = JsonDocument.Parse(File.ReadAllText(RepoPath("docs", "noot", "enemy-inventory.json")));
        var withModel = json.RootElement.GetProperty("enemies").EnumerateArray()
            .Where(x => x.TryGetProperty("model", out var model) && model.ValueKind == JsonValueKind.Object)
            .Select(x => x.GetProperty("id").GetString()!);
        var withoutModel = json.RootElement.GetProperty("noReferenceModel").EnumerateArray()
            .Select(x => x.GetString()!);
        return withModel.Concat(withoutModel)
            .Select(ParseId)
            .Where(x => x is >= 0x10 and <= 0x3F)
            .ToArray();
    }

    private static int[] KnownGaps() => File.ReadAllLines(RepoPath("tools", "noot", "known-gaps.txt"))
        .Where(x => !string.IsNullOrWhiteSpace(x))
        .Select(ParseId)
        .ToArray();

    private static int ParseId(string id) => int.Parse(id.Trim()[2..], NumberStyles.HexNumber);

    private static string RepoPath(params string[] parts)
    {
        var root = new DirectoryInfo(AppContext.BaseDirectory);
        while (!File.Exists(Path.Combine(root.FullName, "biorand.sln")))
            root = root.Parent!;
        return Path.Combine([root.FullName, .. parts]);
    }

    // An 8 byte header followed by 64 empty WAV files.
    private static byte[] SilentSap()
    {
        var sap = new MemoryStream();
        var writer = new BinaryWriter(sap);
        writer.Write(1UL);
        for (var i = 0; i < 64; i++)
        {
            writer.Write("RIFF"u8);
            writer.Write(36);
            writer.Write("WAVEfmt "u8);
            writer.Write(16);
            writer.Write((short)1);
            writer.Write((short)1);
            writer.Write(22050);
            writer.Write(44100);
            writer.Write((short)2);
            writer.Write((short)16);
            writer.Write("data"u8);
            writer.Write(0);
        }
        return sap.ToArray();
    }

    // Lines look like "Setting EM010 to ...", where 0 is the player and 10 the enemy ID.
    private static bool IsCreature(string line) => Convert.ToInt32(line.Substring(11, 2), 16) is >= 0x10 and <= 0x3F;

    /// <summary>
    /// Runs enemy skin randomisation over a small made-up set of skins and returns the choices.
    /// </summary>
    private string[] Run(bool noot, bool randomSkins, int seed = 1)
    {
        var run = Directory.CreateTempSubdirectory("nootmode-run").FullName;
        try
        {
            var data = Path.Combine(_root, "data");
            WriteSkin(data, "[AAA] One", 0x10, 0x11, 0x20, 0x26, 0x4B, 0x50);
            WriteSkin(data, "[AAA] Two", 0x10, 0x20, 0x4B, 0x50, 0x51);
            WriteSkin(data, "[NOOT] Pingu Dog", 0x20);
            WriteSkin(data, "[NOOT] Pingu Zombie", 0x10, 0x11, 0x12);
            WriteNpcSkin(data, 0x10, 0x12, 0x4B, 0x50, 0x51);

            using var randomiser = new Randomiser(data);
            var config = new RandoConfig
            {
                Seed = seed,
                NootNootMode = noot,
                RandomEnemySkins = randomSkins,
                EnabledEnemySkins = Enumerable.Repeat(true, RandoConfig.MaxEnemySkins).ToArray()
            };
            var logPath = Path.Combine(run, "log.txt");
            using (var logger = new RandoLogger(new Progress(), logPath))
            {
                var repository = new FileRepository(Path.Combine(_root, "game"), Path.Combine(run, "mod"));
                randomiser.Value.RandomizeEnemySkins(config, logger, new GameData([]), repository);
            }
            return File.ReadAllLines(logPath)
                .Select(x => x.Trim())
                .Where(x => x.StartsWith("Setting EM"))
                .ToArray();
        }
        finally
        {
            Directory.Delete(run, true);
        }
    }

    private void WriteSkin(string data, string name, params int[] ids)
    {
        var directory = Directory.CreateDirectory(Path.Combine(data, "re2", "emd", name)).FullName;
        foreach (var id in ids)
        {
            File.WriteAllText(Path.Combine(directory, $"EM0{id:X2}.EMD"), name, Encoding.ASCII);
            File.WriteAllText(Path.Combine(directory, $"EM0{id:X2}.TIM"), name, Encoding.ASCII);
        }
    }

    // A skin that replaces enemies with player characters, which needs real model files.
    private void WriteNpcSkin(string data, params int[] ids)
    {
        var xmas = Path.Combine(AppContext.BaseDirectory, "datapacks", "XmasEdition", "re2");
        var npc = Directory.CreateDirectory(Path.Combine(data, "re2", "emd", "npc")).FullName;
        var original = Directory.CreateDirectory(Path.Combine(_root, "game", "pl0", "emd0")).FullName;
        foreach (var id in ids)
        {
            File.WriteAllBytes(Path.Combine(npc, $"EM0{id:X2}.EMD"), []);
            File.Copy(
                Path.Combine(xmas, "emd", "[XMAS] Zombies.Jumpers", "EM010.EMD"),
                Path.Combine(original, $"EM0{id:X2}.EMD"),
                true);
        }
        foreach (var actor in new[] { "Leon", "Santa", "Kendo" })
        {
            var source = Directory.GetFiles(Path.Combine(xmas, "pld0", $"[XMAS] {actor}"))
                .First(x => x.EndsWith(".PLD", StringComparison.OrdinalIgnoreCase));
            var target = Directory.CreateDirectory(Path.Combine(data, "re2", "pld0", actor)).FullName;
            File.Copy(source, Path.Combine(target, Path.GetFileName(source)), true);
        }
    }

    private sealed class Randomiser : IDisposable
    {
        public Re2Randomiser Value { get; } = new(new ReInstallConfig(), null);

        public Randomiser(string data)
        {
            // Drop the built-in datapacks so only the made-up skins are seen.
            Value.DataManager.Dispose();
            Value.DataManager.AddFileSystem(data);
        }

        public void Dispose() => Value.DataManager.Dispose();
    }

    private sealed class Progress : IRandoProgress, IDisposable
    {
        public IDisposable BeginTask(int? player, string message) => this;

        public void Dispose()
        {
        }
    }
}
