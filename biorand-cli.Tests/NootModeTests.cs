using System.Globalization;
using System.Security.Cryptography;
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

    [Theory]
    [InlineData(false, "all")]
    [InlineData(true, "none")]
    [InlineData(true, "other")]
    [InlineData(true, "all")]
    public void Mode_on_overrides_the_selection_of_shipped_skins(bool randomSkins, string ticked)
    {
        WriteSilentSaps();
        var randomiser = new Re2Randomiser(new ReInstallConfig(), null);
        using var dataManager = randomiser.DataManager;
        var skins = randomiser.GetEnemySkins();
        var config = new RandoConfig
        {
            Seed = 1,
            NootNootMode = true,
            NootNootBosses = true,
            RandomEnemySkins = randomSkins,
            EnabledEnemySkins = skins
                .Select(x => ticked == "all" || (ticked == "other" && !x.FileName.StartsWith("[NOOT]")))
                .ToArray()
        };
        var mod = Path.Combine(_root, "mod");
        var logPath = Path.Combine(_root, "log.txt");

        using (var logger = new RandoLogger(new Progress(), logPath))
            randomiser.RandomizeEnemySkins(config, logger, new GameData([]), new FileRepository(Path.Combine(_root, "game"), mod));

        var log = File.ReadAllLines(logPath).Select(x => x.Trim()).ToArray();
        var covered = skins
            .Where(x => x.FileName.StartsWith("[NOOT]"))
            .SelectMany(x => x.EnemyIds)
            .Where(x => x is >= 0x10 and <= 0x3F)
            .Distinct()
            .ToArray();
        Assert.Empty(CreaturesTheGameUses().Except(KnownGaps()).Except(covered.Select(x => (int)x)));
        foreach (var id in covered)
        {
            var expected = id == 0x20 ? "[XMAS] Pingu" : "[NOOT] ";
            var line = Assert.Single(log, x => x.StartsWith($"Setting EM0{id:X2} to "));
            Assert.StartsWith($"Setting EM0{id:X2} to {expected}", line);
        }

        var dogSounds = log.Where(x => x.StartsWith("Setting enemy06.sap#")).ToArray();
        Assert.Equal(12, dogSounds.Length);
        Assert.All(dogSounds, x => Assert.Contains("[XMAS] Pingu", x));
        Assert.NotEqual(SilentSap(), File.ReadAllBytes(Path.Combine(mod, "common", "sound", "enemy", "enemy06.sap")));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void Mode_on_gives_the_dog_the_christmas_pingu(bool randomSkins)
    {
        WriteSkin(Path.Combine(_root, "data"), "[XMAS] Pingu", 0x20);

        var actual = Run(noot: true, randomSkins, ticked: _ => false);

        Assert.Contains("Setting EM020 to [XMAS] Pingu", actual);
    }

    [Fact]
    public void Mode_on_keeps_creature_sounds_from_story_character_skins()
    {
        var data = Path.Combine(_root, "data");
        WriteSkin(data, "[AAA] Story", 0x4B);
        WriteSound(data, "[AAA] Story", "enemy06_0.wav");
        WriteSound(data, "[AAA] Story", "enemy99_0.wav");
        WriteSound(data, "[NOOT] Pingu Dog", "enemy06_1.wav");
        WriteSilentSaps();

        var actual = Run(
            noot: true, randomSkins: true, prefix: "Setting ", ticked: x => x.FileName == "[AAA] Story");

        Assert.Contains("Setting EM04B to [AAA] Story", actual);
        var sounds = actual.Where(x => x.StartsWith("Setting enemy")).Select(x => x.Replace('\\', '/')).ToArray();
        Assert.Equal(
            [
                "Setting enemy99.sap#0 to re2/emd/[AAA] Story/enemy99_0.wav",
                "Setting enemy06.sap#1 to re2/emd/[NOOT] Pingu Dog/enemy06_1.wav"
            ],
            sounds);
    }

    // Captured from the code as it was before the dog was forced to [XMAS] Pingu.
    [Fact]
    public void Mode_off_writes_the_same_models_and_sounds_as_before()
    {
        var data = Path.Combine(_root, "data");
        WriteSound(data, "[AAA] Two", "enemy06_0.wav");
        WriteSound(data, "[NOOT] Pingu Dog", "enemy06_1.wav");
        WriteSound(data, "[XMAS] Pingu", "enemy06_2.wav");
        WriteSkin(data, "[XMAS] Pingu", 0x20);
        WriteSilentSaps();

        var hash = "";

        var actual = Run(noot: false, randomSkins: true, seed: 1, prefix: "Setting ", inspect: mod => hash = HashFiles(mod));

        string[] expected =
        [
            "Setting EM020 to [XMAS] Pingu",
            "Setting enemy06.sap#2 to re2/emd/[XMAS] Pingu/enemy06_2.wav",
            "Setting EM010 to [AAA] One",
            "Setting EM050 to Leon",
            "Setting EM011 to Original",
            "Setting EM04B to Original",
            "Setting EM026 to [AAA] One",
            "Setting EM012 to Kendo",
            "Setting EM051 to Original"
        ];
        Assert.Equal(expected, actual.Select(x => x.Replace('\\', '/')));
        Assert.Equal("E8B5F23C8EEE4EE98A93FBBC5511457D1FDF493D7E075D26ED2998444C5C378F", hash);
    }

    // Captured from the code as it was before NootNootBosses changed skin selection.
    [Theory]
    [InlineData(1,
        "Setting EM020 to Original; Setting EM010 to [AAA] One; Setting EM051 to Original; Setting EM026 to Original; Setting EM02A to Original; Setting EM04B to Santa; Setting EM032 to [AAA] Boss; Setting enemy12.sap#0 to re2/emd/[AAA] Boss/enemy12_0.wav; Setting EM050 to Kendo; Setting EM011 to [AAA] One; Setting EM012 to Original",
        "13CA849A46152866CF945148552F95FCA9E5219AE4E4CACE477D2AEBAF6C5589")]
    [InlineData(23,
        "Setting EM010 to [AAA] One; Setting EM04B to [AAA] One; Setting EM051 to Original; Setting EM011 to [AAA] One; Setting EM050 to Kendo; Setting EM020 to Original; Setting EM032 to Original; Setting EM02A to Original; Setting EM026 to [AAA] One; Setting EM012 to Original",
        "1B3D45FD96F72049ED5876A5FED67E8A5B9AC7F7805E8359F4466393C216F57D")]
    public void Both_off_gives_the_same_output_as_before(int seed, string expected, string expectedHash)
    {
        var (lines, hash) = RunWithBosses(noot: false, bosses: false, seed);

        Assert.Equal(expected, string.Join("; ", lines));
        Assert.Equal(expectedHash, hash);
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(true, false)]
    [InlineData(false, true)]
    [InlineData(true, true)]
    public void Mode_covers_creatures_and_bosses_setting_covers_bosses(bool noot, bool bosses)
    {
        for (var seed = 0; seed < 10; seed++)
        {
            var off = RunWithBosses(noot: false, bosses: false, seed).Lines;

            var actual = RunWithBosses(noot, bosses, seed).Lines;

            // The choice logged for an enemy, or null if it was not touched
            static string? Choice(string[] lines, string id) =>
                lines.SingleOrDefault(x => x.StartsWith($"Setting EM0{id} to "))?[17..];

            Assert.Equal(bosses ? "[NOOT] Pingu Tyrant" : Choice(off, "2A"), Choice(actual, "2A"));
            // Birkin 3 has no [NOOT] skin
            Assert.Equal(bosses ? "Original" : Choice(off, "32"), Choice(actual, "32"));
            foreach (var id in new[] { "10", "11", "12" })
                Assert.Equal(noot ? "[NOOT] Pingu Zombie" : Choice(off, id), Choice(actual, id));
            Assert.Equal(noot ? "[XMAS] Pingu" : Choice(off, "20"), Choice(actual, "20"));
            foreach (var id in new[] { "4B", "50", "51" })
                Assert.Equal(Choice(off, id), Choice(actual, id));
            Assert.Equal(bosses, actual.Contains("Setting enemy12.sap#1 to re2/emd/[NOOT] Pingu Tyrant/enemy12_1.wav"));
        }
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void Bosses_setting_alone_without_random_skins_only_changes_bosses(bool randomSkins)
    {
        var (lines, _) = RunWithBosses(noot: false, bosses: true, seed: 1, randomSkins, ticked: _ => false);

        Assert.Equal(
            [
                "Setting EM02A to [NOOT] Pingu Tyrant",
                "Setting enemy12.sap#1 to re2/emd/[NOOT] Pingu Tyrant/enemy12_1.wav"
            ],
            lines);
    }

    // Adds boss skins to the made-up set. No [NOOT] or Pingu skin is ticked by default.
    private (string[] Lines, string Hash) RunWithBosses(
        bool noot, bool bosses, int seed, bool randomSkins = true, Func<EnemySkin, bool>? ticked = null)
    {
        var data = Path.Combine(_root, "data");
        WriteSkin(data, "[AAA] Boss", 0x2A, 0x32);
        WriteSkin(data, "[NOOT] Pingu Tyrant", 0x2A);
        WriteSkin(data, "[XMAS] Pingu", 0x20);
        WriteSound(data, "[AAA] Boss", "enemy12_0.wav");
        WriteSound(data, "[NOOT] Pingu Tyrant", "enemy12_1.wav");
        WriteSilentSaps();
        var hash = "";
        var lines = Run(
            noot, randomSkins, seed, prefix: "Setting ",
            ticked: ticked ?? (x => !x.FileName.StartsWith("[NOOT]") && !x.FileName.StartsWith("[XMAS]")),
            inspect: mod => hash = HashFiles(mod), bosses: bosses);
        return (lines.Select(x => x.Replace('\\', '/')).ToArray(), hash);
    }

    // One hash over the names and contents of every file the run wrote.
    private static string HashFiles(string directory)
    {
        var files = Directory.GetFiles(directory, "*", SearchOption.AllDirectories)
            .Select(x => (name: Path.GetRelativePath(directory, x).Replace('\\', '/'), path: x))
            .OrderBy(x => x.name, StringComparer.Ordinal)
            .Select(x => $"{x.name} {Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(x.path)))}");
        return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(string.Join('\n', files))));
    }

    private void WriteSilentSaps()
    {
        var sounds = Directory.CreateDirectory(Path.Combine(_root, "game", "common", "sound", "enemy")).FullName;
        var silence = SilentSap();
        for (var i = 0; i < 100; i++)
            File.WriteAllBytes(Path.Combine(sounds, $"enemy{i:00}.sap"), silence);
    }

    private static void WriteSound(string data, string skin, string name)
    {
        var directory = Directory.CreateDirectory(Path.Combine(data, "re2", "emd", skin)).FullName;
        File.Copy(
            Path.Combine(AppContext.BaseDirectory, "datapacks", "XmasEdition", "re2", "emd", "[XMAS] Pingu", "enemy06_0.wav"),
            Path.Combine(directory, name),
            true);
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
    private string[] Run(
        bool noot, bool randomSkins, int seed = 1, string prefix = "Setting EM", Func<EnemySkin, bool>? ticked = null,
        Action<string>? inspect = null, bool bosses = false)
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
                NootNootBosses = bosses,
                RandomEnemySkins = randomSkins,
                EnabledEnemySkins = ticked == null
                    ? Enumerable.Repeat(true, RandoConfig.MaxEnemySkins).ToArray()
                    : randomiser.Value.GetEnemySkins().Select(ticked).ToArray()
            };
            var logPath = Path.Combine(run, "log.txt");
            using (var logger = new RandoLogger(new Progress(), logPath))
            {
                var repository = new FileRepository(Path.Combine(_root, "game"), Path.Combine(run, "mod"));
                randomiser.Value.RandomizeEnemySkins(config, logger, new GameData([]), repository);
            }
            inspect?.Invoke(Path.Combine(run, "mod"));
            return File.ReadAllLines(logPath)
                .Select(x => x.Trim())
                .Where(x => x.StartsWith(prefix))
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
