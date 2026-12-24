using System.Text.RegularExpressions;
using IntelOrca.Biohazard.BioRand.RE2;
using NootSoundAudit;
using Xunit;

namespace IntelOrca.Biohazard.BioRand.Cli.Tests;

/// <summary>
/// Fails if a [NOOT] non-boss creature can still make a normal noise. The banks come from the sound
/// audit's creature table, which holds no bosses.
/// </summary>
public sealed class NootCreatureSapCoverageTests : IDisposable
{
    private const byte Spider = 0x25;
    private const byte BabySpider = 0x26;

    private static readonly string Root = FindRoot();
    private static readonly string ShippedEmd =
        Path.Combine(Root, "Noot Files", "DATAPACKS", "NootEdition", "data", "re2", "emd");
    private static readonly CreatureTable Table =
        CreatureTable.Read(Path.Combine(Root, "tools", "noot", "creature-sound-banks.json"));

    // ID to the reason it may fail. Only Baby Spider may be listed, and only while
    // docs/noot/known-gaps.md lists its sounds as a gap. It does not: the Spider's files cover it.
    private static readonly Dictionary<byte, string> AllowedGaps = new();

    private readonly string _emd = Directory.CreateTempSubdirectory("noot-creature-saps").FullName;

    public void Dispose() => Directory.Delete(_emd, true);

    private static string FindRoot()
    {
        var root = new DirectoryInfo(AppContext.BaseDirectory);
        while (!File.Exists(Path.Combine(root!.FullName, "biorand.sln")))
            root = root.Parent;
        return root.FullName;
    }

    // A bank is left out only if none of its creatures has a model to make a skin from
    // (tools/noot/known-gaps.txt), which is Cockroach's.
    private static IEnumerable<CreatureBankEntry> CheckedBanks()
    {
        var noModel = File.ReadAllLines(Path.Combine(Root, "tools", "noot", "known-gaps.txt"))
            .Where(x => x.Length != 0)
            .Select(x => Convert.ToInt32(x, 16))
            .ToHashSet();
        return Table.Banks.Where(x => !x.Ids.All(id => noModel.Contains(id)));
    }

    public static TheoryData<string, int[]> Banks()
    {
        var helper = new Re2EnemyHelper();
        var data = new TheoryData<string, int[]>();
        foreach (var bank in CheckedBanks())
        {
            var names = bank.Ids.Select(x => helper.GetEnemyName((byte)x).Trim());
            data.Add(string.Join(", ", names), bank.Ids.Select(x => (int)x).ToArray());
        }
        return data;
    }

    [Theory]
    [MemberData(nameof(Banks))]
    public void Every_slot_of_the_creature_bank_is_replaced(string creatures, int[] ids)
    {
        var bank = Table.Banks.Single(x => x.Ids.Select(id => (int)id).SequenceEqual(ids));

        var failures = Check(creatures, bank, ShippedEmd, new Re2EnemyHelper().GetEnemySapNumber, AllowedGaps.Keys);

        Assert.True(failures.Count == 0, string.Join(Environment.NewLine, failures));
    }

    [Fact]
    public void Only_a_documented_baby_spider_gap_is_allowed()
    {
        Assert.All(AllowedGaps, x =>
        {
            Assert.Equal(BabySpider, x.Key);
            Assert.False(string.IsNullOrWhiteSpace(x.Value));
            Assert.Matches("(?im)baby spider.*sound|sound.*baby spider",
                File.ReadAllText(Path.Combine(Root, "docs", "noot", "known-gaps.md")));
        });
    }

    [Fact]
    public void Missing_slots_are_named()
    {
        AddSkin("[NOOT] Dog", "EM020.EMD", "enemy06_0.wav", "enemy06_2.wav", "enemy06_3.ogg");

        var failure = Assert.Single(Check("Dog", BankOf(0x20), _emd, _ => 6, []));

        Assert.Equal("Dog (bank 12, enemy06): [NOOT] Dog is missing slots 1, 3, 4, 5, 6, 7, 8, 9, 10, 11", failure);
    }

    [Fact]
    public void Missing_sap_is_reported()
    {
        var failure = Assert.Single(Check("Dog", BankOf(0x20), _emd, _ => 0, []));

        Assert.Equal("Dog (bank 12): GetEnemySapNumber(0x20) returns 0", failure);
    }

    [Fact]
    public void Missing_skin_is_reported()
    {
        var failure = Assert.Single(Check("Dog", BankOf(0x20), _emd, _ => 6, []));

        Assert.Equal("Dog (bank 12, enemy06): no [NOOT] skin folder, all 12 slots are missing", failure);
    }

    [Fact]
    public void Sap_with_no_expected_slot_count_is_reported()
    {
        var failure = Assert.Single(Check("Dog", BankOf(0x20), _emd, _ => 99, []));

        Assert.Equal("Dog (bank 12, enemy99): no expected slot count", failure);
    }

    [Fact]
    public void Allowed_creature_does_not_excuse_the_rest_of_its_bank()
    {
        var failures = Check("Spiders", BankOf(Spider), _emd, x => (byte)(x == Spider ? 11 : 0), [BabySpider]);

        Assert.Equal("Spiders (bank 16, enemy11): no [NOOT] skin folder, all 11 slots are missing",
            Assert.Single(failures));
    }

    private static CreatureBankEntry BankOf(byte id) => Table.Banks.Single(x => x.Ids.Contains(id));

    private void AddSkin(string name, params string[] files)
    {
        var folder = Directory.CreateDirectory(Path.Combine(_emd, name)).FullName;
        foreach (var file in files)
            File.WriteAllBytes(Path.Combine(folder, file), []);
    }

    /// <summary>
    /// One message per problem. A skin folder belongs to the bank if it has the model of any of its
    /// creatures, and each such folder must hold every slot, as the randomiser may pick any of them.
    /// </summary>
    private static List<string> Check(
        string creatures,
        CreatureBankEntry bank,
        string emdDirectory,
        Func<byte, byte> getSapNumber,
        IReadOnlyCollection<byte> allowed)
    {
        var bankName = $"{creatures} (bank {bank.Bank?.ToString() ?? "none"}";
        var failures = new List<string>();
        var saps = new SortedSet<int>();
        foreach (byte id in bank.Ids)
        {
            if (allowed.Contains(id))
                continue;

            var sap = getSapNumber(id);
            if (sap == 0)
                failures.Add($"{bankName}): GetEnemySapNumber(0x{id:X2}) returns 0");
            else
                saps.Add(sap);
        }

        var skins = Directory.EnumerateDirectories(emdDirectory)
            .Where(x => Path.GetFileName(x).StartsWith("[NOOT]", StringComparison.OrdinalIgnoreCase))
            .Where(x => Directory.EnumerateFiles(x).Any(f => bank.Ids.Any(id =>
                Path.GetFileName(f).Equals($"EM0{id:X2}.EMD", StringComparison.OrdinalIgnoreCase))))
            .Order(StringComparer.Ordinal)
            .ToArray();
        foreach (var sap in saps)
        {
            var name = $"{bankName}, enemy{sap:00})";
            if (!Table.Slots.TryGetValue(sap, out var count))
            {
                failures.Add($"{name}: no expected slot count");
                continue;
            }
            if (skins.Length == 0)
                failures.Add($"{name}: no [NOOT] skin folder, all {count} slots are missing");

            foreach (var skin in skins)
            {
                var written = Directory.EnumerateFiles(skin)
                    .Select(x => Regex.Match(Path.GetFileName(x), $"^enemy{sap:00}_([0-9]+)\\.wav$", RegexOptions.IgnoreCase))
                    .Where(x => x.Success)
                    .Select(x => int.Parse(x.Groups[1].Value));
                var missing = SoundAudit.Unreplaced(count, written);
                if (missing.Length != 0)
                    failures.Add($"{name}: {Path.GetFileName(skin)} is missing slots {string.Join(", ", missing)}");
            }
        }
        return failures;
    }
}
