using IntelOrca.Biohazard.Script.Opcodes;
using NootSoundAudit;
using Xunit;

namespace IntelOrca.Biohazard.BioRand.Cli.Tests;

public sealed class NootTyrantSapCheckTests : IDisposable
{
    private const byte Tyrant1 = 0x2A;
    private const byte Tyrant2 = 0x2B;
    private const byte Tyrant3 = 0x2C;

    private readonly string _root = Directory.CreateTempSubdirectory("noot-tyrant-sap").FullName;

    private string EmdDirectory => Path.Combine(_root, "emd");
    private string GameDirectory => Path.Combine(_root, "game");

    public NootTyrantSapCheckTests()
    {
        var skin = Directory.CreateDirectory(Path.Combine(EmdDirectory, "[NOOT] Tyrant")).FullName;
        foreach (var file in new[] { "EM02A.EMD", "EM02B.EMD", "EM02C.EMD", "enemy12_0.wav", "enemy12_3.wav" })
            File.WriteAllBytes(Path.Combine(skin, file), []);
    }

    public void Dispose() => Directory.Delete(_root, true);

    private void AddSap(int sap, int slots)
    {
        var folder = Directory.CreateDirectory(Path.Combine(GameDirectory, "common", "sound", "enemy")).FullName;
        using var writer = new BinaryWriter(File.Create(Path.Combine(folder, $"enemy{sap:00}.sap")));
        writer.Write(1UL);
        for (var i = 0; i < slots; i++)
        {
            writer.Write("RIFF"u8);
            writer.Write(4);
            writer.Write(new byte[4]);
        }
    }

    private static SceEmSetOpcode Enemy(byte type, byte bank) => new() { Type = type, SoundBank = bank };

    private static BossRoomAudit Rooms(params SceEmSetOpcode[] opcodes) =>
        BossRoomAudit.Aggregate(RoomBankAudit.Enemies("100", 0, opcodes));

    private TyrantSapCheck Check(BossRoomAudit rooms) =>
        TyrantSapCheck.Create(SoundAudit.Create(EmdDirectory, GameDirectory), rooms);

    private static Tyrant Of(TyrantSapCheck check, byte id) => check.Tyrants.Single(x => x.Id == id);

    [Fact]
    public void Bank_that_loads_the_guessed_sap_confirms_it()
    {
        AddSap(12, 3);

        var check = Check(Rooms(Enemy(Tyrant2, 18), Enemy(Tyrant2, 0)));

        Assert.Equal(SapVerdict.Confirmed, Of(check, Tyrant2).Verdict);
        Assert.Contains(
            "| 0, 18 | 0: muted; 18: `enemy12` | `enemy12`: 3 slots, skin writes 0, 3, unwritten 1-2, not in sap 3 | confirmed |",
            check.ToMarkdown());
    }

    [Fact]
    public void Bank_that_loads_another_sap_contradicts_the_guess_and_names_it()
    {
        AddSap(12, 4);
        AddSap(59, 20);

        var check = Check(Rooms(Enemy(Tyrant3, 18), Enemy(Tyrant3, 21)));

        Assert.Equal(SapVerdict.Contradicted, Of(check, Tyrant3).Verdict);
        Assert.Contains("| contradicted: points to `enemy59` |", check.ToMarkdown());
    }

    [Theory]
    [InlineData(33)] // no known sap
    [InlineData(21)] // its sap file is absent
    [InlineData(0)] // muted
    public void Bank_without_a_measured_sap_is_not_measured(byte bank)
    {
        AddSap(12, 4);

        var check = Check(Rooms(Enemy(Tyrant2, 18), Enemy(Tyrant3, bank)));

        Assert.Equal(SapVerdict.NotMeasured, Of(check, Tyrant3).Verdict);
        Assert.Equal(SapVerdict.NotMeasured, Of(check, Tyrant1).Verdict);
    }

    [Fact]
    public void Nothing_is_measured_without_a_game_install()
    {
        var audit = SoundAudit.Create(EmdDirectory, expectedSlots: new Dictionary<int, int> { [12] = 28 });
        // Even with room banks, expected slot counts must not count as measured
        var rooms = Rooms(Enemy(Tyrant1, 18), Enemy(Tyrant2, 21));

        foreach (var check in new[] { TyrantSapCheck.Create(audit, BossRoomAudit.Create(null)), TyrantSapCheck.Create(audit, rooms) })
        {
            Assert.Equal([0x2A, 0x2B, 0x2C], check.Tyrants.Select(x => x.Id));
            Assert.All(check.Tyrants, x => Assert.Equal(SapVerdict.NotMeasured, x.Verdict));
            Assert.Contains("## Tyrant sap check", check.ToMarkdown());
        }
    }
}
