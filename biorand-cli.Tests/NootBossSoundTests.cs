using IntelOrca.Biohazard.BioRand.RE2;
using NootSoundAudit;
using Xunit;

namespace IntelOrca.Biohazard.BioRand.Cli.Tests;

public sealed class NootBossSoundTests : IDisposable
{
    private readonly string _root = Directory.CreateTempSubdirectory("noot-boss-audit").FullName;

    public void Dispose() => Directory.Delete(_root, true);

    [Theory]
    [InlineData(0x27, 16, true)]
    [InlineData(0x28, 59, true)]
    [InlineData(0x2A, 12, false)]
    [InlineData(0x2B, 12, true)]
    [InlineData(0x2C, 12, true)]
    [InlineData(0x30, 19, true)]
    [InlineData(0x31, 20, true)]
    [InlineData(0x32, 23, true)]
    [InlineData(0x33, 23, true)]
    [InlineData(0x34, 23, true)]
    [InlineData(0x36, 59, true)]
    [InlineData(0x37, 59, true)]
    public void Each_boss_has_a_sap(byte id, byte sap, bool nootOnly)
    {
        var helper = new Re2EnemyHelper();

        Assert.Equal(sap, helper.GetEnemySapNumber(id));
        Assert.Equal(nootOnly, helper.IsNootOnlySap(id));
    }

    [Fact]
    public void Audit_reports_a_bosses_bank_sap_count_and_written_slots()
    {
        var skin = Directory.CreateDirectory(Path.Combine(_root, "[NOOT] G Adult")).FullName;
        foreach (var file in new[] { "em028.EMD", "enemy59_1.wav", "enemy59_2.wav" })
            File.WriteAllBytes(Path.Combine(skin, file), []);

        var audit = SoundAudit.Create(_root, expectedSlots: new Dictionary<int, int> { [59] = 20 });

        Assert.Equal(SoundAudit.BossIds, audit.Bosses.Select(x => x.Id));
        var report = Report.ToMarkdown(audit);
        Assert.Contains("| 0x28 | G ADULT | 21 | `enemy59` | 20 | `enemy59`: 1-2 |", report);
        Assert.DoesNotContain("NO SAP MAPPING", report);
        Assert.Contains("| `enemy59`: 1-2 | `enemy59`: 0, 3-19 |", report);
    }

    [Fact]
    public void Shipped_noot_boss_skins_fill_every_expected_slot_of_their_saps()
    {
        var root = new DirectoryInfo(AppContext.BaseDirectory);
        while (!File.Exists(Path.Combine(root!.FullName, "biorand.sln")))
            root = root.Parent;
        var expected = SoundAudit.ReadExpectedSlots(
            Path.Combine(root.FullName, "tools", "noot", "boss-sap-slots.json"));

        var audit = SoundAudit.Create(
            Path.Combine(root.FullName, "Noot Files", "DATAPACKS", "NootEdition", "data", "re2", "emd"),
            expectedSlots: expected);

        // Birkin 3 is the only boss without a [NOOT] skin.
        Assert.Equal([0x32], audit.Bosses.Where(x => x.Written.Count == 0).Select(x => x.Id));
        foreach (var boss in audit.Bosses.Where(x => x.Written.Count != 0))
        {
            Assert.Contains(boss.Written, x => x.Sap == boss.Sap);
            foreach (var sap in boss.Written)
            {
                Assert.True(sap.Missing is { Count: 0 }, $"{boss.Name} enemy{sap.Sap:00} has uncovered slots");
            }
        }
    }
}
