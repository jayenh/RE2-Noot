using System.Reflection;
using System.Text.RegularExpressions;
using IntelOrca.Biohazard.Script.Opcodes;
using NootSoundAudit;
using Xunit;

namespace IntelOrca.Biohazard.BioRand.Cli.Tests;

public sealed class NootCreatureSoundAuditTests : IDisposable
{
    private static readonly string Root = FindRoot();
    private static readonly CreatureTable Table =
        CreatureTable.Read(Path.Combine(Root, "tools", "noot", "creature-sound-banks.json"));

    private readonly string _emd = Directory.CreateTempSubdirectory("noot-creature-audit").FullName;

    public void Dispose() => Directory.Delete(_emd, true);

    private static string FindRoot()
    {
        var root = new DirectoryInfo(AppContext.BaseDirectory);
        while (!File.Exists(Path.Combine(root!.FullName, "biorand.sln")))
            root = root.Parent;
        return root.FullName;
    }

    private void AddSkin(string name, params string[] files)
    {
        var folder = Directory.CreateDirectory(Path.Combine(_emd, name)).FullName;
        foreach (var file in files)
            File.WriteAllBytes(Path.Combine(folder, file), []);
    }

    [Fact]
    public void Table_lists_every_non_boss_creature_once()
    {
        // Arms, alligator, crow, lickers, spiders, cockroach, ivies, vines, moth and dog
        byte[] expected = [32, 33, 34, 35, 36, 37, 38, 41, 45, 46, 47, 57, 58];

        Assert.Equal(expected, Table.Banks.SelectMany(x => x.Ids).Order());
    }

    [Fact]
    public void Table_banks_match_set_enemy()
    {
        var assembly = Assembly.Load("IntelOrca.Biohazard.BioRand");
        var type = assembly.GetType("IntelOrca.Biohazard.BioRand.RE2.Re2EnemyHelper", true)!;
        var setEnemy = type.GetMethod("SetEnemy")!;
        var helper = Activator.CreateInstance(type);

        foreach (var bank in Table.Banks)
        {
            foreach (var id in bank.Ids)
            {
                var enemy = new SceEmSetOpcode();
                setEnemy.Invoke(helper, [new RandoConfig(), new Rng(0), enemy, null, id]);
                Assert.Equal(bank.Bank ?? 0, enemy.SoundBank);
            }
        }
    }

    [Fact]
    public void Table_slot_counts_cover_every_datapack_sound()
    {
        var files = Directory.EnumerateDirectories(Root)
            .SelectMany(x => Directory.Exists(Path.Combine(x, "DATAPACKS"))
                ? Directory.EnumerateFiles(Path.Combine(x, "DATAPACKS"), "*", SearchOption.AllDirectories)
                : []);
        foreach (var file in files)
        {
            var match = Regex.Match(Path.GetFileName(file), "^enemy([0-9][0-9])_([0-9]+)\\.(wav|ogg)$", RegexOptions.IgnoreCase);
            if (match.Success && Table.Slots.TryGetValue(int.Parse(match.Groups[1].Value), out var count))
                Assert.True(int.Parse(match.Groups[2].Value) < count, file);
        }
        Assert.All(Table.Banks.SelectMany(x => x.Saps), x => Assert.Contains(x, Table.Slots.Keys));
    }

    [Theory]
    [InlineData(4, new[] { 0, 2 }, new[] { 1, 3 })]
    [InlineData(2, new[] { 0, 1, 5 }, new int[0])]
    [InlineData(3, new int[0], new[] { 0, 1, 2 })]
    public void Unreplaced_slots_are_those_nothing_writes(int count, int[] written, int[] expected)
    {
        Assert.Equal(expected, SoundAudit.Unreplaced(count, written));
    }

    [Fact]
    public void Missing_sap_is_reported_with_the_expected_sap_slots()
    {
        AddSkin("[NOOT] Dog", "EM020.EMD", "enemy06_0.wav", "enemy06_2.wav");

        var audit = SoundAudit.Create(_emd, creatureTable: Table);
        var dog = audit.Creatures.Single(x => x.Bank == 12);

        Assert.Null(dog.CodeSap);
        Assert.Equal(6, dog.Sap);
        Assert.Equal([0, 2], dog.Written);
        Assert.Equal([1, 3, 4, 5, 6, 7, 8, 9, 10, 11], dog.Unreplaced);
        Assert.Contains("| **MISSING** | `enemy06` | 12 (unconfirmed) | 0, 2 | 1, 3-11 |", Report.ToMarkdown(audit));
    }

    [Fact]
    public void Missing_sap_with_no_expected_sap_is_unknown()
    {
        var audit = SoundAudit.Create(_emd, creatureTable: Table);
        var arms = audit.Creatures.Single(x => x.Bank == 17);

        Assert.Null(arms.Sap);
        Assert.Null(arms.SlotCount);
        Assert.Null(arms.Unreplaced);
        Assert.Contains("| **MISSING** | unknown | unknown | none | unknown |", Report.ToMarkdown(audit));
    }

    [Fact]
    public void Creatures_on_one_bank_share_the_skin_that_writes_it()
    {
        AddSkin("[NOOT] Spider", "EM025.EMD", "enemy11_0.wav");

        var row = SoundAudit.Create(_emd, creatureTable: Table).Creatures.Single(x => x.Bank == 16);

        Assert.Equal(2, row.Creatures.Count);
        Assert.Equal([0], row.Written);
    }
}
