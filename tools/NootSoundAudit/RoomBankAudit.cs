using IntelOrca.Biohazard;
using IntelOrca.Biohazard.Extensions;
using IntelOrca.Biohazard.Room;
using IntelOrca.Biohazard.Script;
using IntelOrca.Biohazard.Script.Opcodes;

namespace NootSoundAudit;

/// <summary>One SceEmSet opcode of a room. <see cref="Player"/> is 0 for Leon and 1 for Claire.</summary>
public sealed record RoomEnemy(string Room, int Player, byte Type, byte SoundBank);

/// <summary>
/// The opcodes of one zombie type on one sound bank. <see cref="Flagged"/> is set where no [NOOT]
/// zombie skin writes a sap for the bank, except for bank 0, which is muted.
/// </summary>
public sealed record RoomBank(int Number, int Opcodes, IReadOnlyList<string> Rooms, bool Flagged);

public sealed record RoomZombie(int Id, string Name, IReadOnlyList<RoomBank> Banks);

public sealed record RoomBankAudit(IReadOnlyList<RoomZombie> Zombies, int RoomsRead, IReadOnlyList<string> Unreadable)
{
    /// <param name="emdDirectory">The data/re2/emd folder of the [NOOT] datapack.</param>
    /// <param name="gameDir">The RE2 install.</param>
    public static RoomBankAudit Create(string emdDirectory, string gameDir)
    {
        var (enemies, roomsRead, unreadable) = ReadRooms(gameDir);
        return Aggregate(emdDirectory, enemies) with { RoomsRead = roomsRead, Unreadable = unreadable };
    }

    /// <summary>The SceEmSet opcodes of every main game room in the install.</summary>
    internal static (List<RoomEnemy> Enemies, int RoomsRead, List<string> Unreadable) ReadRooms(string gameDir)
    {
        var enemies = new List<RoomEnemy>();
        var unreadable = new List<string>();
        var roomsRead = 0;
        foreach (var (path, player) in FindRooms(gameDir))
        {
            // ROOM1000.RDT is room 100 of player 0
            var room = Path.GetFileNameWithoutExtension(path).Substring(4, 3).ToUpperInvariant();
            try
            {
                var builder = new OpcodeBuilder();
                Rdt.FromData(BioVersion.Biohazard2, File.ReadAllBytes(path)).ReadScript(builder);
                enemies.AddRange(Enemies(room, player, builder.ToArray()));
                roomsRead++;
            }
            catch (Exception)
            {
                // A broken room must not hide the others, so it is listed instead
                unreadable.Add(Path.GetFileName(path));
            }
        }
        return (enemies, roomsRead, unreadable);
    }

    public static IEnumerable<RoomEnemy> Enemies(string room, int player, IEnumerable<OpcodeBase> opcodes) =>
        opcodes.OfType<SceEmSetOpcode>().Select(x => new RoomEnemy(room, player, x.Type, x.SoundBank));

    /// <summary>A row for every zombie type, whether or not a room uses it. Other enemies are left out.</summary>
    public static RoomBankAudit Aggregate(string emdDirectory, IEnumerable<RoomEnemy> enemies)
    {
        var helper = new SoundAudit.EnemyHelper();
        var covered = SoundAudit.Create(emdDirectory).Banks
            .Where(x => x.Covered)
            .Select(x => x.Number)
            .ToHashSet();
        var byType = enemies.ToLookup(x => x.Type);
        var zombies = Enumerable.Range(0, 256)
            .Select(x => (byte)x)
            .Where(helper.IsZombie)
            .Select(id => new RoomZombie(
                id,
                helper.GetName(id),
                byType[id]
                    .GroupBy(x => x.SoundBank)
                    .OrderBy(x => x.Key)
                    .Select(x => new RoomBank(
                        x.Key,
                        x.Count(),
                        x.OrderBy(e => e.Room, StringComparer.Ordinal)
                            .ThenBy(e => e.Player)
                            .Select(e => $"{e.Room} {(e.Player == 0 ? "Leon" : "Claire")}")
                            .Distinct()
                            .ToArray(),
                        x.Key != 0 && !covered.Contains(x.Key)))
                    .ToArray()))
            .ToArray();
        return new RoomBankAudit(zombies, 0, []);
    }

    /// <summary>The main game rooms of both players, in the install's data folder or the install itself.</summary>
    private static List<(string Path, int Player)> FindRooms(string gameDir)
    {
        var roots = SoundAudit.Children(gameDir, "data").Append(gameDir).ToArray();
        var rooms = new List<(string, int)>();
        for (var player = 0; player < 2; player++)
        {
            var directory = roots
                .SelectMany(x => SoundAudit.Children(x, $"pl{player}"))
                .SelectMany(x => SoundAudit.Children(x, "rdt"))
                .FirstOrDefault()
                ?? throw new DirectoryNotFoundException($"No Pl{player}/Rdt folder found in '{gameDir}' or its data folder.");
            rooms.AddRange(Directory.EnumerateFiles(directory)
                .Where(IsMainGameRoom)
                .Order(StringComparer.OrdinalIgnoreCase)
                .Select(x => (x, player)));
        }
        return rooms;
    }

    private static bool IsMainGameRoom(string path)
    {
        var name = Path.GetFileName(path);
        return name.Length == "ROOM0000.RDT".Length &&
            name.StartsWith("ROOM", StringComparison.OrdinalIgnoreCase) &&
            name.EndsWith(".RDT", StringComparison.OrdinalIgnoreCase) &&
            char.IsDigit(name[4]);
    }
}
