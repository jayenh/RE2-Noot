namespace NootSoundAudit;

/// <summary>A bank of one boss type. <see cref="Flagged"/> is set where it has no [NOOT] sap.</summary>
public sealed record BossBank(int Number, bool Flagged);

/// <summary><see cref="Uses"/> holds each room, player and bank once.</summary>
public sealed record RoomBoss(int Id, string Name, IReadOnlyList<BossBank> Banks, IReadOnlyList<RoomEnemy> Uses);

/// <summary>The sound banks the room scripts give bosses. <see cref="Skipped"/> says why no room was scanned.</summary>
public sealed record BossRoomAudit(
    IReadOnlyList<RoomBoss> Bosses,
    int RoomsRead,
    IReadOnlyList<string> Unreadable,
    string? Skipped)
{
    /// <param name="gameDir">The RE2 install, or null to skip the scan.</param>
    public static BossRoomAudit Create(string? gameDir)
    {
        if (gameDir == null)
            return Skip("no game install was given (`--game-dir`).");
        try
        {
            var (enemies, roomsRead, unreadable) = RoomBankAudit.ReadRooms(gameDir);
            return Aggregate(enemies) with { RoomsRead = roomsRead, Unreadable = unreadable };
        }
        catch (DirectoryNotFoundException e)
        {
            // The rest of the report only needs the sounds, so it is still written
            return Skip(e.Message);
        }
    }

    private static BossRoomAudit Skip(string reason) => new([], 0, [], reason);

    /// <summary>A row for every boss type, whether or not a room uses it. Other enemies are left out.</summary>
    public static BossRoomAudit Aggregate(IEnumerable<RoomEnemy> enemies)
    {
        var helper = new SoundAudit.EnemyHelper();
        // A bank has a [NOOT] sap if the code gives it to a boss that has one
        var mapped = SoundAudit.BossBanks
            .Where(x => helper.GetSapNumber((byte)x.Key) != 0)
            .Select(x => x.Value)
            .ToHashSet();
        var byType = enemies.ToLookup(x => (int)x.Type);
        var bosses = SoundAudit.BossIds
            .Select(id =>
            {
                var uses = byType[id]
                    .Distinct()
                    .OrderBy(x => x.Room, StringComparer.Ordinal)
                    .ThenBy(x => x.Player)
                    .ThenBy(x => x.SoundBank)
                    .ToArray();
                // Bank 0 is muted, so it needs no sap
                var banks = uses
                    .Select(x => (int)x.SoundBank)
                    .Distinct()
                    .Order()
                    .Select(x => new BossBank(x, x != 0 && !mapped.Contains(x)))
                    .ToArray();
                return new RoomBoss(id, helper.GetName((byte)id), banks, uses);
            })
            .ToArray();
        return new BossRoomAudit(bosses, 0, [], null);
    }
}
