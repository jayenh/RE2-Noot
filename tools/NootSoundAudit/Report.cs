using System.Text;

namespace NootSoundAudit;

public static class Report
{
    public static string ToMarkdown(SoundAudit audit)
    {
        var text = new StringBuilder();
        void Line(string line = "") => text.Append(line).Append('\n');

        Line("# Zombie sound audit");
        Line();
        if (audit.CountsAreExpected)
        {
            Line("Slot counts are the expected ones from `tools/noot/zombie-sap-slots.json` and `boss-sap-slots.json` (boss counts are minimums), not measured from a game install.");
            Line();
        }
        Line("## Sound banks");
        Line();
        Line("| Bank | Zombies | Sap | Slots in sap | Written by a [NOOT] skin |");
        Line("|---|---|---|---|---|");
        foreach (var bank in audit.Banks)
        {
            var sap = bank.Sap is int number ? SapName(number) : "unmapped";
            var count = bank.Sap is int x ? Count(audit, x) : "unknown";
            Line($"| {bank.Number} | {string.Join(", ", bank.Zombies)} | {sap} | {count} | {(bank.Covered ? "yes" : "**NO**")} |");
        }
        Line();
        Line("## Uncovered banks");
        Line();
        var uncovered = audit.Banks.Where(x => !x.Covered).ToArray();
        foreach (var bank in uncovered)
        {
            var reason = bank.Sap is int sap
                ? $"no [NOOT] zombie skin writes {SapName(sap)}"
                : "the code maps it to no sap";
            Line($"- Bank {bank.Number} ({string.Join(", ", bank.Zombies)}): {reason}.");
        }
        if (uncovered.Length == 0)
            Line("None.");

        Line();
        Line("## Bosses");
        Line();
        Line("Bank `room` means the code leaves the room's own bank. See [boss-sounds.md](boss-sounds.md) for how sure each sap is.");
        Line();
        Line("| ID | Boss | Bank | Sap | Slots in sap | Slots written by [NOOT] skins | Slots missing |");
        Line("|---|---|---|---|---|---|---|");
        foreach (var boss in audit.Bosses)
        {
            var sap = boss.Sap is int number ? SapName(number) : "**NO SAP MAPPING**";
            var count = boss.Sap is int x ? Count(audit, x) : "unknown";
            var written = boss.Written.Count == 0
                ? "none"
                : string.Join("; ", boss.Written.Select(s => $"{SapName(s.Sap)}: {Ranges(s.Written)}"));
            var missing = boss.Written.Count == 0
                ? "no [NOOT] skin"
                : boss.Written.All(s => s.Missing is { Count: 0 })
                    ? "none"
                    : string.Join("; ", boss.Written.Select(s =>
                        $"{SapName(s.Sap)}: {(s.Missing == null ? "unknown" : Ranges(s.Missing))}"));
            Line($"| 0x{boss.Id:X2} | {boss.Name} | {boss.SoundBank?.ToString() ?? "room"} | {sap} | {count} | {written} | {missing} |");
        }

        foreach (var folder in audit.Folders)
        {
            Line();
            Line($"## {folder.Name}");
            Line();
            Line("| Sap | Slots in sap | Slots written | Slots missing |");
            Line("|---|---|---|---|");
            foreach (var sap in folder.Saps)
            {
                var missing = sap.Missing == null ? "unknown" : Ranges(sap.Missing);
                Line($"| {SapName(sap.Sap)} | {Count(audit, sap.Sap)} | {Ranges(sap.Written)} | {missing} |");
            }
        }
        if (audit.Folders.Count == 0)
        {
            Line();
            Line("No [NOOT] zombie skin folders found.");
        }

        if (audit.Creatures.Count != 0)
        {
            Line();
            Line("## Creature sound banks");
            Line();
            Line("| Bank | Creatures | Sap in code | Sap checked | Slots in sap | Slots written | Slots unreplaced |");
            Line("|---|---|---|---|---|---|---|");
            foreach (var row in audit.Creatures)
            {
                var bank = row.Bank?.ToString() ?? "none";
                var codeSap = row.CodeSap is int code ? SapName(code) : "**MISSING**";
                var sap = row.Sap is int number ? SapName(number) : "unknown";
                var count = row.SlotCount?.ToString() ?? "unknown";
                if (row.Unconfirmed)
                    count += " (unconfirmed)";
                var unreplaced = row.Unreplaced == null ? "unknown" : Ranges(row.Unreplaced);
                Line($"| {bank} | {string.Join(", ", row.Creatures)} | {codeSap} | {sap} | {count} | {Ranges(row.Written)} | {unreplaced} |");
            }
        }
        return text.ToString();
    }

    internal static string SapName(int sap) => $"`enemy{sap:00}`";

    private static string Count(SoundAudit audit, int sap) => audit.SlotCounts[sap]?.ToString() ?? "unknown";

    /// <summary>Sorted indices, with runs shortened, such as "0-3, 7".</summary>
    internal static string Ranges(IReadOnlyList<int> indices)
    {
        var parts = new List<string>();
        for (var i = 0; i < indices.Count; i++)
        {
            var first = indices[i];
            while (i + 1 < indices.Count && indices[i + 1] == indices[i] + 1)
                i++;
            parts.Add(first == indices[i] ? $"{first}" : $"{first}-{indices[i]}");
        }
        return parts.Count == 0 ? "none" : string.Join(", ", parts);
    }
}
