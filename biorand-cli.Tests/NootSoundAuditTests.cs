using NootSoundAudit;
using Xunit;

namespace IntelOrca.Biohazard.BioRand.Cli.Tests;

public sealed class NootSoundAuditTests : IDisposable
{
    private readonly string _root = Directory.CreateTempSubdirectory("noot-sound-audit").FullName;

    private string EmdDirectory => Path.Combine(_root, "emd");
    private string GameDirectory => Path.Combine(_root, "game");

    public void Dispose() => Directory.Delete(_root, true);

    private void AddSkin(string name, params string[] files)
    {
        var folder = Directory.CreateDirectory(Path.Combine(EmdDirectory, name)).FullName;
        foreach (var file in files)
            File.WriteAllBytes(Path.Combine(folder, file), []);
    }

    private void AddSap(int sap, int slots)
    {
        var folder = Directory.CreateDirectory(Path.Combine(GameDirectory, "Data", "Common", "Sound", "Enemy")).FullName;
        using var writer = new BinaryWriter(File.Create(Path.Combine(folder, $"ENEMY{sap:00}.SAP")));
        writer.Write(1UL);
        for (var i = 0; i < slots; i++)
        {
            // An empty RIFF chunk of i + 4 bytes, so slots differ in length.
            writer.Write("RIFF"u8);
            writer.Write(i + 4);
            writer.Write(new byte[i + 4]);
        }
    }

    [Fact]
    public void Slots_are_counted_from_the_game_saps()
    {
        AddSkin("[NOOT] Zombie", "EM010.EMD");
        AddSap(4, 0);
        AddSap(5, 1);
        AddSap(50, 30);

        var audit = SoundAudit.Create(EmdDirectory, GameDirectory);

        Assert.Equal(0, audit.SlotCounts[4]);
        Assert.Equal(1, audit.SlotCounts[5]);
        Assert.Equal(30, audit.SlotCounts[50]);
        Assert.Null(audit.SlotCounts[52]);
    }

    [Fact]
    public void Banks_map_to_the_saps_in_the_enemy_helper()
    {
        AddSkin("[NOOT] Zombie", "EM010.EMD");

        var audit = SoundAudit.Create(EmdDirectory);

        Assert.Equal([1, 9, 45, 46, 47], audit.Banks.Select(x => x.Number));
        Assert.Equal([37, 50, 52, 5, 4], audit.Banks.Select(x => x.Sap));
    }

    [Fact]
    public void Missing_slots_are_listed_for_each_zombie_skin()
    {
        AddSkin("[NOOT] Zombie", "EM010.EMD", "enemy50_0.wav", "enemy50_2.ogg", "enemy50_2.wav");
        AddSkin("[NOOT] Dog", "EM020.EMD", "enemy06_0.wav");
        AddSap(50, 4);

        var audit = SoundAudit.Create(EmdDirectory, GameDirectory);

        var folder = Assert.Single(audit.Folders);
        Assert.Equal("[NOOT] Zombie", folder.Name);
        var sap = folder.Saps.Single(x => x.Sap == 50);
        Assert.Equal([0, 2], sap.Written);
        Assert.Equal([1, 3], sap.Missing);
        Assert.Contains("| `enemy50` | 4 | 0, 2 | 1, 3 |", Report.ToMarkdown(audit));
    }

    [Fact]
    public void Shipped_noot_zombie_skins_fill_every_expected_slot()
    {
        var root = new DirectoryInfo(AppContext.BaseDirectory);
        while (!File.Exists(Path.Combine(root!.FullName, "biorand.sln")))
            root = root.Parent;
        var expected = SoundAudit.ReadExpectedSlots(
            Path.Combine(root.FullName, "tools", "noot", "zombie-sap-slots.json"));

        var audit = SoundAudit.Create(
            Path.Combine(root.FullName, "Noot Files", "DATAPACKS", "NootEdition", "data", "re2", "emd"),
            expectedSlots: expected);

        Assert.Equal([4, 5, 37, 50, 52], expected.Keys.Order());
        Assert.All(audit.Banks, x => Assert.True(x.Covered, $"Bank {x.Number} has no covering sap"));
        Assert.NotEmpty(audit.Folders);
        foreach (var folder in audit.Folders)
        {
            foreach (var (sap, count) in expected)
            {
                var written = folder.Saps.Single(x => x.Sap == sap).Written;
                var missing = Enumerable.Range(0, count).Except(written).ToArray();
                Assert.True(missing.Length == 0, $"{folder.Name} enemy{sap:00} lacks slots {string.Join(", ", missing)}");
            }
        }
    }

    [Fact]
    public void Unwritten_banks_are_flagged()
    {
        AddSkin("[NOOT] Zombie", "EM011.EMD", "enemy50_0.wav");

        var audit = SoundAudit.Create(EmdDirectory);

        Assert.Equal([1, 45, 46, 47], audit.Banks.Where(x => !x.Covered).Select(x => x.Number));
        var report = Report.ToMarkdown(audit);
        Assert.Contains("| 1 | ZOMBIE BRAD | `enemy37` | unknown | **NO** |", report);
        Assert.Contains("| `enemy50` | unknown | 0 | unknown |", report);
    }
}
