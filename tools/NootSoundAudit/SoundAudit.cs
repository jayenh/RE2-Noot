using System.Reflection;
using System.Text.Json;
using System.Text.RegularExpressions;
using IntelOrca.Biohazard;

namespace NootSoundAudit;

/// <summary>A zombie sound bank. <see cref="Sap"/> is null where the code has no entry.</summary>
public sealed record Bank(int Number, IReadOnlyList<string> Zombies, int? Sap, bool Covered);

/// <summary>The slots a skin folder writes in one sap. <see cref="Missing"/> is null if the slot count is unknown.</summary>
public sealed record SapSlots(int Sap, IReadOnlyList<int> Written, IReadOnlyList<int>? Missing);

public sealed record SkinFolder(string Name, IReadOnlyList<SapSlots> Saps);

/// <summary>
/// One sap of a creature bank. <see cref="CodeSap"/> is what GetEnemySapNumber returns, null if
/// missing. <see cref="Sap"/> is the sap the slots are about: the code's, else the expected one,
/// else one the skin writes, else null. <see cref="Unreplaced"/> is null if the count is unknown.
/// </summary>
public sealed record CreatureSap(
    int? Bank,
    IReadOnlyList<string> Creatures,
    int? CodeSap,
    int? Sap,
    int? SlotCount,
    bool Unconfirmed,
    IReadOnlyList<int> Written,
    IReadOnlyList<int>? Unreplaced);

/// <summary>
/// A boss. <see cref="SoundBank"/> is null where the code never sets one (the room's own is kept),
/// and <see cref="Sap"/> where the code has no entry. <see cref="Written"/> holds the slots its
/// [NOOT] skins write in each sap, including its own sap; it is empty if the boss has no skin.
/// </summary>
public sealed record Boss(int Id, string Name, int? SoundBank, int? Sap, IReadOnlyList<SapSlots> Written);

public sealed record SoundAudit(
    IReadOnlyList<Bank> Banks,
    IReadOnlyDictionary<int, int?> SlotCounts,
    IReadOnlyList<SkinFolder> Folders,
    bool CountsAreExpected,
    IReadOnlyList<Boss> Bosses)
{
    /// <summary>Empty unless a creature table is given.</summary>
    public IReadOnlyList<CreatureSap> Creatures { get; init; } = [];

    public static readonly IReadOnlyList<int> ZombieBanks = [1, 9, 45, 46, 47];

    public static readonly IReadOnlyList<int> BossIds =
        [0x27, 0x28, 0x2A, 0x2B, 0x2C, 0x30, 0x31, 0x32, 0x33, 0x34, 0x36, 0x37];

    // The banks Re2EnemyHelper.SetEnemy gives bosses.
    internal static readonly Dictionary<int, int> BossBanks = new()
    {
        [0x27] = 20,
        [0x28] = 21,
        [0x2A] = 18,
        [0x30] = 24
    };

    /// <param name="emdDirectory">The data/re2/emd folder of the [NOOT] datapack.</param>
    /// <param name="gameDir">The RE2 install, or null to use the expected slot counts.</param>
    /// <param name="expectedSlots">Sap number to slot count, used only without a game install.</param>
    /// <param name="creatureTable">The non-boss creature banks, or null to audit zombies only.</param>
    public static SoundAudit Create(
        string emdDirectory,
        string? gameDir = null,
        IReadOnlyDictionary<int, int>? expectedSlots = null,
        CreatureTable? creatureTable = null)
    {
        var helper = new EnemyHelper();
        var zombies = Enumerable.Range(0, 256).Select(x => (byte)x).Where(helper.IsZombie).ToArray();
        var bankSaps = ZombieBanks.ToDictionary(
            bank => bank,
            bank => zombies
                .Where(x => helper.GetSoundBank(x) == bank)
                .Select(helper.GetNootSapNumber)
                .Where(x => x != 0)
                .Distinct()
                .Select(x => (int?)x)
                .SingleOrDefault());

        var folders = NootFolders(emdDirectory)
            .Where(x => IsZombieSkin(x, helper))
            .Order(StringComparer.Ordinal)
            .Select(x => (Name: Path.GetFileName(x), Written: ReadWrittenSlots(x)))
            .ToArray();

        var saps = bankSaps.Values.OfType<int>()
            .Concat(folders.SelectMany(x => x.Written.Keys))
            .Distinct()
            .Order()
            .ToArray();

        var bossSkins = BossIds.ToDictionary(
            id => id,
            id => Directory.EnumerateDirectories(emdDirectory)
                .Where(x => Path.GetFileName(x).StartsWith("[NOOT]", StringComparison.OrdinalIgnoreCase))
                .Where(x => Directory.EnumerateFiles(x)
                    .Any(f => Path.GetFileName(f).Equals($"EM0{id:X2}.EMD", StringComparison.OrdinalIgnoreCase)))
                .ToArray());
        var bossWritten = BossIds.ToDictionary(
            id => id,
            id => bossSkins[id]
                .SelectMany(ReadWrittenSlots)
                .GroupBy(x => x.Key, x => x.Value)
                .ToDictionary(x => x.Key, x => x.SelectMany(s => s).Distinct().Order().ToArray()));
        var bossSaps = BossIds.ToDictionary(
            id => id,
            id => helper.GetSapNumber((byte)id) is var sap && sap != 0 ? sap : (int?)null);

        var soundDir = gameDir == null ? null : FindSoundDirectory(gameDir);
        var allSaps = saps
            .Concat(bossSaps.Values.OfType<int>())
            .Concat(bossWritten.Values.SelectMany(x => x.Keys))
            .Distinct();
        var slotCounts = allSaps.ToDictionary(x => x, x => soundDir != null
            ? CountSlots(soundDir, x)
            : expectedSlots != null && expectedSlots.TryGetValue(x, out var expected) ? expected : (int?)null);

        // A skin that writes nothing in its boss's own sap still lists it, as all missing.
        foreach (var id in BossIds)
        {
            if (bossSkins[id].Length != 0 && bossSaps[id] is int sap)
                bossWritten[id].TryAdd(sap, []);
        }

        var covered = folders.SelectMany(x => x.Written.Keys).ToHashSet();
        var banks = ZombieBanks
            .Select(bank => new Bank(
                bank,
                zombies.Where(x => helper.GetSoundBank(x) == bank).Select(helper.GetName).ToArray(),
                bankSaps[bank],
                bankSaps[bank] is int sap && covered.Contains(sap)))
            .ToArray();

        return new SoundAudit(
            banks,
            slotCounts,
            folders.Select(folder => new SkinFolder(
                folder.Name,
                saps.Select(sap =>
                {
                    var written = folder.Written.GetValueOrDefault(sap) ?? [];
                    return Slots(sap, written, slotCounts[sap]);
                }).ToArray())).ToArray(),
            gameDir == null && expectedSlots != null,
            BossIds.Select(id => new Boss(
                id,
                helper.GetName((byte)id),
                BossBanks.TryGetValue(id, out var bank) ? bank : null,
                bossSaps[id],
                bossWritten[id]
                    .OrderBy(x => x.Key)
                    .Select(x => Slots(x.Key, x.Value, slotCounts[x.Key]))
                    .ToArray())).ToArray())
        {
            Creatures = creatureTable == null ? [] : AuditCreatures(emdDirectory, soundDir, creatureTable, helper)
        };
    }

    private static CreatureSap[] AuditCreatures(
        string emdDirectory,
        string? soundDir,
        CreatureTable table,
        EnemyHelper helper)
    {
        var folders = NootFolders(emdDirectory)
            .Select(x => (Ids: ReadSkinIds(x).ToArray(), Written: ReadWrittenSlots(x)))
            .ToArray();
        return table.Banks.SelectMany(bank =>
        {
            var names = bank.Ids.Select(helper.GetName).ToArray();
            var codeSap = bank.Ids
                .Select(helper.GetSapNumber)
                .Where(x => x != 0)
                .Distinct()
                .Select(x => (int?)x)
                .SingleOrDefault();
            var skins = folders.Where(x => x.Ids.Intersect(bank.Ids).Any()).ToArray();

            var saps = codeSap is int code ? [code]
                : bank.Saps.Count != 0 ? bank.Saps
                : skins.SelectMany(x => x.Written.Keys).Distinct().Order().ToArray();
            return saps.Select(x => (int?)x).DefaultIfEmpty(null).Select(sap =>
            {
                var written = sap is int number
                    ? skins.SelectMany(x => x.Written.GetValueOrDefault(number) ?? []).Distinct().Order().ToArray()
                    : [];
                int? count = sap is not int n ? null
                    : soundDir != null ? CountSlots(soundDir, n)
                    : table.Slots.TryGetValue(n, out var expected) ? expected : null;
                var unreplaced = count is int total ? Unreplaced(total, written) : null;
                return new CreatureSap(bank.Bank, names, codeSap, sap, count, soundDir == null && count != null, written, unreplaced);
            });
        }).ToArray();
    }

    /// <summary>The slots of a sap with <paramref name="count"/> slots that nothing writes.</summary>
    public static int[] Unreplaced(int count, IEnumerable<int> written) =>
        Enumerable.Range(0, count).Except(written).ToArray();

    private static SapSlots Slots(int sap, int[] written, int? count) =>
        new(sap, written, count is int n ? Unreplaced(n, written) : null);

    /// <summary>Reads tools/noot/zombie-sap-slots.json.</summary>
    public static IReadOnlyDictionary<int, int> ReadExpectedSlots(string path)
    {
        using var json = JsonDocument.Parse(File.ReadAllText(path));
        return json.RootElement.EnumerateObject().ToDictionary(
            x => int.Parse(x.Name.AsSpan("enemy".Length)),
            x => x.Value.GetProperty("slots").GetInt32());
    }

    private static IEnumerable<string> NootFolders(string emdDirectory) =>
        Directory.EnumerateDirectories(emdDirectory)
            .Where(x => Path.GetFileName(x).StartsWith("[NOOT]", StringComparison.OrdinalIgnoreCase));

    private static IEnumerable<byte> ReadSkinIds(string folder) =>
        Directory.EnumerateFiles(folder)
            .Select(x => Regex.Match(Path.GetFileName(x), "^em0([0-9a-f]{2})\\.emd$", RegexOptions.IgnoreCase))
            .Where(x => x.Success)
            .Select(x => Convert.ToByte(x.Groups[1].Value, 16));

    private static bool IsZombieSkin(string folder, EnemyHelper helper) =>
        ReadSkinIds(folder).Any(helper.IsZombie);

    /// <summary>Sap number to slot indices, from the file names the randomiser reads.</summary>
    private static Dictionary<int, int[]> ReadWrittenSlots(string folder) =>
        Directory.EnumerateFiles(folder)
            .Select(x => Regex.Match(Path.GetFileName(x), "enemy([0-9][0-9])_([0-9]+)(\\.ogg|\\.wav)", RegexOptions.IgnoreCase))
            .Where(x => x.Success)
            .GroupBy(x => int.Parse(x.Groups[1].Value), x => int.Parse(x.Groups[2].Value))
            .ToDictionary(x => x.Key, x => x.Distinct().Order().ToArray());

    /// <summary>common/sound/enemy, in the install's data folder or the install itself.</summary>
    private static string FindSoundDirectory(string gameDir)
    {
        foreach (var root in Children(gameDir, "data").Append(gameDir))
        {
            var found = Children(root, "common")
                .SelectMany(x => Children(x, "sound"))
                .SelectMany(x => Children(x, "enemy"))
                .FirstOrDefault();
            if (found != null)
                return found;
        }
        throw new DirectoryNotFoundException($"No common/sound/enemy folder found in '{gameDir}' or its data folder.");
    }

    // Game installs differ in letter case, which matters on Linux.
    internal static IEnumerable<string> Children(string directory, string name) =>
        Directory.EnumerateDirectories(directory)
            .Where(x => Path.GetFileName(x).Equals(name, StringComparison.OrdinalIgnoreCase));

    private static int? CountSlots(string soundDir, int sap)
    {
        var path = Directory.EnumerateFiles(soundDir)
            .FirstOrDefault(x => Path.GetFileName(x).Equals($"enemy{sap:00}.sap", StringComparison.OrdinalIgnoreCase));
        return path == null ? null : new SapFile(path).WavFiles.Count;
    }

    /// <summary>The randomiser's enemy helper is internal, so it is called by reflection.</summary>
    internal sealed class EnemyHelper
    {
        private readonly Type _type = Assembly.Load("IntelOrca.Biohazard.BioRand")
            .GetType("IntelOrca.Biohazard.BioRand.RE2.Re2EnemyHelper", true)!;
        private readonly object _instance;

        public EnemyHelper() => _instance = Activator.CreateInstance(_type)!;

        public bool IsZombie(byte id) => (bool)Call("IsZombie", id);

        public string GetName(byte id) => ((string)Call("GetEnemyName", id)).Trim();

        public byte GetSapNumber(byte id) => (byte)Call("GetEnemySapNumber", id);

        public byte GetNootSapNumber(byte id) => (byte)Call("GetNootSapNumber", id, true);

        public byte GetSoundBank(byte id) => (byte)Call("GetZombieSoundBank", id);

        private object Call(string method, params object[] args) =>
            _type.GetMethod(method, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static)!
                .Invoke(_instance, args)!;
    }
}
