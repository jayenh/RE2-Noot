using IntelOrca.Biohazard.Script.Opcodes;
using NootSoundAudit;
using Xunit;

namespace IntelOrca.Biohazard.BioRand.Cli.Tests;

public sealed class NootBossRoomAuditTests
{
    private const byte Cop = 0x10;
    private const byte Tyrant1 = 0x2A;
    private const byte Tyrant2 = 0x2B;
    private const byte Birkin1 = 0x30;

    private static SceEmSetOpcode Enemy(byte type, byte bank) => new() { Type = type, SoundBank = bank };

    private static BossRoomAudit Audit(params SceEmSetOpcode[] opcodes) =>
        BossRoomAudit.Aggregate(RoomBankAudit.Enemies("100", 0, opcodes));

    private static RoomBoss Boss(BossRoomAudit audit, byte type) => audit.Bosses.Single(x => x.Id == type);

    [Fact]
    public void Banks_are_listed_per_boss_type()
    {
        var audit = Audit(Enemy(Tyrant1, 18), Enemy(Cop, 9), Enemy(Birkin1, 24), Enemy(Tyrant2, 33), Enemy(Tyrant2, 18));

        Assert.Equal([18], Boss(audit, Tyrant1).Banks.Select(x => x.Number));
        Assert.Equal([18, 33], Boss(audit, Tyrant2).Banks.Select(x => x.Number));
        Assert.Equal([24], Boss(audit, Birkin1).Banks.Select(x => x.Number));
        Assert.Equal(SoundAudit.BossIds, audit.Bosses.Select(x => x.Id));
    }

    [Fact]
    public void Unmapped_bank_is_flagged()
    {
        var audit = Audit(Enemy(Tyrant2, 33), Enemy(Tyrant2, 18), Enemy(Tyrant2, 0));

        Assert.Equal(
            [new BossBank(0, false), new BossBank(18, false), new BossBank(33, true)],
            Boss(audit, Tyrant2).Banks);
        Assert.Contains("| 0, 18, 33 **NO SAP** |", BossRoomReport.ToMarkdown(audit));
    }

    [Fact]
    public void Rooms_and_players_are_listed_once_each()
    {
        var enemies = RoomBankAudit.Enemies("101", 1, [Enemy(Tyrant1, 18)])
            .Concat(RoomBankAudit.Enemies("100", 0, [Enemy(Tyrant1, 18), Enemy(Tyrant1, 18)]));

        var report = BossRoomReport.ToMarkdown(BossRoomAudit.Aggregate(enemies));

        var rows = report.Split('\n').Where(x => x.EndsWith("| 18 |") && x.Contains("| 10")).ToArray();
        Assert.Equal(2, rows.Length);
        Assert.Contains("| 100 | Leon | 18 |", rows[0]);
        Assert.Contains("| 101 | Claire | 18 |", rows[1]);
    }

    [Fact]
    public void Scan_is_skipped_without_a_game_install()
    {
        var report = BossRoomReport.ToMarkdown(BossRoomAudit.Create(null));

        Assert.Contains("## Boss room banks", report);
        Assert.Contains("Boss room scan skipped", report);
    }

    [Fact]
    public void Scan_is_skipped_without_room_folders()
    {
        var game = Directory.CreateTempSubdirectory("noot-boss-rooms").FullName;
        try
        {
            Assert.NotNull(BossRoomAudit.Create(game).Skipped);
        }
        finally
        {
            Directory.Delete(game);
        }
    }
}
