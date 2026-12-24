using IntelOrca.Biohazard.Script.Opcodes;
using NootSoundAudit;
using Xunit;

namespace IntelOrca.Biohazard.BioRand.Cli.Tests;

public sealed class NootRoomBankAuditTests : IDisposable
{
    private const byte Cop = 0x10;
    private const byte Girl = 0x13;
    private const byte Dog = 0x20;

    private readonly string _root = Directory.CreateTempSubdirectory("noot-room-banks").FullName;

    private string EmdDirectory => Path.Combine(_root, "emd");

    public NootRoomBankAuditTests()
    {
        // Covers bank 9 (enemy50) only
        var folder = Directory.CreateDirectory(Path.Combine(EmdDirectory, "[NOOT] Zombie")).FullName;
        File.WriteAllBytes(Path.Combine(folder, "EM010.EMD"), []);
        File.WriteAllBytes(Path.Combine(folder, "enemy50_0.wav"), []);
    }

    public void Dispose() => Directory.Delete(_root, true);

    private static SceEmSetOpcode Enemy(byte type, byte bank) => new() { Type = type, SoundBank = bank };

    private RoomBankAudit Audit(params SceEmSetOpcode[] opcodes) =>
        RoomBankAudit.Aggregate(EmdDirectory, RoomBankAudit.Enemies("100", 0, opcodes));

    private static RoomBank Bank(RoomBankAudit audit, byte type) =>
        Assert.Single(audit.Zombies.Single(x => x.Id == type).Banks);

    [Fact]
    public void Covered_bank_is_not_flagged()
    {
        var bank = Bank(Audit(Enemy(Cop, 9)), Cop);

        Assert.False(bank.Flagged);
    }

    [Fact]
    public void Uncovered_bank_is_flagged()
    {
        var audit = Audit(Enemy(Girl, 45), Enemy(Cop, 10));

        Assert.True(Bank(audit, Girl).Flagged);
        Assert.True(Bank(audit, Cop).Flagged);
        Assert.Contains("45 (x1) **NO SAP**", RoomBankReport.ToMarkdown(audit));
    }

    [Fact]
    public void Muted_bank_is_listed_but_not_flagged()
    {
        var audit = Audit(Enemy(Cop, 0));

        Assert.False(Bank(audit, Cop).Flagged);
        Assert.Contains("| 0 (x1) | 1 | 0: 100 Leon |", RoomBankReport.ToMarkdown(audit));
    }

    [Fact]
    public void Non_zombies_are_left_out()
    {
        var audit = Audit(Enemy(Dog, 12));

        Assert.DoesNotContain(audit.Zombies, x => x.Id == Dog);
        Assert.All(audit.Zombies, x => Assert.Empty(x.Banks));
        Assert.Contains(audit.Zombies, x => x.Name == "ZOMBIE BRAD");
    }

    [Fact]
    public void Opcodes_are_counted_across_rooms_and_players()
    {
        var enemies = RoomBankAudit.Enemies("100", 0, [Enemy(Cop, 9), Enemy(Cop, 9)])
            .Concat(RoomBankAudit.Enemies("101", 1, [Enemy(Cop, 9)]));

        var bank = Bank(RoomBankAudit.Aggregate(EmdDirectory, enemies), Cop);

        Assert.Equal(3, bank.Opcodes);
        Assert.Equal(["100 Leon", "101 Claire"], bank.Rooms);
    }

    [Fact]
    public void Unreadable_rooms_of_both_players_are_listed()
    {
        var game = Path.Combine(_root, "game");
        foreach (var player in new[] { 0, 1 })
        {
            var folder = Directory.CreateDirectory(Path.Combine(game, "Data", $"PL{player}", "RDT")).FullName;
            File.WriteAllBytes(Path.Combine(folder, $"ROOM100{player}.RDT"), []);
        }

        var audit = RoomBankAudit.Create(EmdDirectory, game);

        Assert.Equal(0, audit.RoomsRead);
        Assert.Equal(["ROOM1000.RDT", "ROOM1001.RDT"], audit.Unreadable);
    }
}
