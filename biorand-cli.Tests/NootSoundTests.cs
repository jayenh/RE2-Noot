using System.Text.Json;
using System.Text.RegularExpressions;
using Xunit;

namespace IntelOrca.Biohazard.BioRand.Cli.Tests;

public class NootSoundTests
{
    private static readonly string Noot = RepoPath("Noot Files", "DATAPACKS", "NootEdition", "data", "re2", "emd");
    private static readonly string Xmas = RepoPath("Christmas Files", "DATAPACKS", "XmasEdition", "data", "re2", "emd");

    [Fact]
    public void Noot_sounds_are_exactly_the_mapped_pingu_clips()
    {
        using var map = ReadMap();
        var saps = map.RootElement.GetProperty("saps");
        var folders = map.RootElement.GetProperty("folders");
        Assert.Equal(
            Directory.GetDirectories(Noot, "[NOOT]*").Select(x => Path.GetFileName(x)!).Order(StringComparer.Ordinal),
            folders.EnumerateObject().Select(x => x.Name).Order(StringComparer.Ordinal));

        foreach (var folder in folders.EnumerateObject())
        {
            var expected = folder.Value.EnumerateArray()
                .SelectMany(sap => saps.TryGetProperty(sap.GetString()!, out var slots)
                    ? slots.EnumerateObject()
                        .Select(slot => (
                            File: $"{sap.GetString()}_{slot.Name}.wav",
                            Clip: slot.Value.GetProperty("clip").GetInt32()))
                    : [])
                .ToDictionary(x => x.File, x => x.Clip);
            // Boss saps also get every slot in the boss slot table the map leaves out.
            using var bossTable = JsonDocument.Parse(File.ReadAllText(RepoPath("tools", "noot", "boss-sap-slots.json")));
            foreach (var sap in folder.Value.EnumerateArray())
                if (bossTable.RootElement.TryGetProperty(sap.GetString()!, out var boss))
                    for (var slot = 0; slot < boss.GetProperty("slots").GetInt32(); slot++)
                        expected.TryAdd($"{sap.GetString()}_{slot}.wav", slot % 12);
            // Creature saps in the audit table also get every slot in it.
            using var creatureTable = JsonDocument.Parse(File.ReadAllText(RepoPath("tools", "noot", "creature-sound-banks.json")));
            foreach (var sap in folder.Value.EnumerateArray())
                if (creatureTable.RootElement.GetProperty("saps").TryGetProperty(sap.GetString()!, out var creature))
                    for (var slot = 0; slot < creature.GetProperty("slots").GetInt32(); slot++)
                        expected.TryAdd($"{sap.GetString()}_{slot}.wav", slot % 12);
            // Zombie folders also get every slot in the zombie slot table the map leaves out.
            if (Directory.GetFiles(Path.Combine(Noot, folder.Name))
                .Any(x => Regex.IsMatch(Path.GetFileName(x), @"^EM01[0-9A-F]\.EMD$", RegexOptions.IgnoreCase)))
            {
                using var table = JsonDocument.Parse(File.ReadAllText(RepoPath("tools", "noot", "zombie-sap-slots.json")));
                foreach (var sap in table.RootElement.EnumerateObject())
                    for (var slot = 0; slot < sap.Value.GetProperty("slots").GetInt32(); slot++)
                        expected.TryAdd($"{sap.Name}_{slot}.wav", slot % 12);
            }
            var actual = Directory.GetFiles(Path.Combine(Noot, folder.Name))
                .Where(x => Path.GetFileName(x).StartsWith("enemy", StringComparison.OrdinalIgnoreCase))
                .ToArray();

            Assert.Equal(
                expected.Keys.Order(StringComparer.Ordinal),
                actual.Select(x => Path.GetFileName(x)!).Order(StringComparer.Ordinal));
            foreach (var file in actual)
            {
                var clip = expected[Path.GetFileName(file)];
                Assert.InRange(clip, 0, 11);
                Assert.Equal(
                    File.ReadAllBytes(Path.Combine(Xmas, "[XMAS] Pingu", $"enemy06_{clip}.wav")),
                    File.ReadAllBytes(file));
            }
        }
    }

    /// <summary>
    /// The randomiser fails on a slot the game's sap does not have, so only slots that a
    /// Christmas skin replaces are safe to map.
    /// </summary>
    [Fact]
    public void Mapped_slots_are_the_ones_the_christmas_skins_replace()
    {
        var christmas = Directory.GetFiles(Xmas, "enemy*", SearchOption.AllDirectories)
            .Select(x => Regex.Match(Path.GetFileName(x), @"^(enemy\d\d)_(\d+)\.(wav|ogg)$", RegexOptions.IgnoreCase))
            .Where(x => x.Success)
            .GroupBy(x => x.Groups[1].Value.ToLowerInvariant())
            .ToDictionary(x => x.Key, x => x.Select(m => int.Parse(m.Groups[2].Value)).Distinct().Order().ToArray());

        using var map = ReadMap();
        foreach (var sap in map.RootElement.GetProperty("saps").EnumerateObject())
        {
            Assert.Equal(christmas[sap.Name], sap.Value.EnumerateObject().Select(x => int.Parse(x.Name)).Order());
        }
    }

    [Fact]
    public void Arms_and_alligator_have_a_file_for_every_slot_of_their_sap()
    {
        foreach (var (folder, sap) in new[] { ("[NOOT] Pingu Arms", "enemy15"), ("[NOOT] Pingu Alligator", "enemy17") })
        {
            using var table = JsonDocument.Parse(File.ReadAllText(RepoPath("tools", "noot", "creature-sound-banks.json")));
            var slots = table.RootElement.GetProperty("saps").GetProperty(sap).GetProperty("slots").GetInt32();
            var files = Directory.GetFiles(Path.Combine(Noot, folder), $"{sap}_*.wav")
                .Select(x => Path.GetFileName(x)).Order(StringComparer.Ordinal);
            Assert.Equal(
                Enumerable.Range(0, slots).Select(i => $"{sap}_{i}.wav").Order(StringComparer.Ordinal),
                files);
        }
    }

    [Theory]
    [InlineData("[NOOT] Pingu Crow", "enemy07")]
    [InlineData("[NOOT] Pingu Licker", "enemy08", "enemy09")]
    [InlineData("[NOOT] Pingu Spider", "enemy11")] // Also Baby Spider, which shares the sap
    [InlineData("[NOOT] Pingu Ivy", "enemy13")] // Ivy and Purple Ivy
    [InlineData("[NOOT] Pingu Vines", "enemy13", "enemy14")]
    [InlineData("[NOOT] Pingu Moth", "enemy18")]
    [InlineData("[NOOT] Pingu Quadruped", "enemy06")] // Dog
    public void Creatures_have_a_file_for_every_slot_of_their_saps(string folder, params string[] saps)
    {
        using var table = JsonDocument.Parse(File.ReadAllText(RepoPath("tools", "noot", "creature-sound-banks.json")));
        var expected = saps.SelectMany(sap => Enumerable
            .Range(0, table.RootElement.GetProperty("saps").GetProperty(sap).GetProperty("slots").GetInt32())
            .Select(i => $"{sap}_{i}.wav"));
        var files = Directory.GetFiles(Path.Combine(Noot, folder), "enemy*")
            .Select(x => Path.GetFileName(x));

        Assert.Equal(expected.Order(StringComparer.Ordinal), files.Order(StringComparer.Ordinal));
    }

    private static JsonDocument ReadMap() =>
        JsonDocument.Parse(File.ReadAllText(RepoPath("tools", "noot", "sound-map.json")));

    private static string RepoPath(params string[] parts)
    {
        var root = new DirectoryInfo(AppContext.BaseDirectory);
        while (!File.Exists(Path.Combine(root.FullName, "biorand.sln")))
            root = root.Parent!;
        return Path.Combine([root.FullName, .. parts]);
    }
}
