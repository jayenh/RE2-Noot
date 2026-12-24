using System.Text;

namespace NootSoundAudit;

public enum SapVerdict
{
    Confirmed,
    Contradicted,
    NotMeasured
}

/// <summary>
/// A room bank of a Tyrant. <see cref="Sap"/> is the sap the bank loads, null if not known, and
/// <see cref="SlotCount"/> is null unless that sap was measured in a game install.
/// </summary>
public sealed record TyrantBank(int Number, int? Sap, int? SlotCount);

/// <summary><see cref="Guess"/> is the sap the code gives this Tyrant.</summary>
public sealed record Tyrant(
    int Id,
    string Name,
    int? Guess,
    IReadOnlyList<int> Written,
    IReadOnlyList<TyrantBank> Banks,
    SapVerdict Verdict);

/// <summary>Checks the Tyrant sap numbers against the measured saps and the boss room banks. It only reports.</summary>
public sealed record TyrantSapCheck(IReadOnlyList<Tyrant> Tyrants)
{
    public static TyrantSapCheck Create(SoundAudit audit, BossRoomAudit rooms)
    {
        // The only bank to sap pairs known are those of the bosses the code gives a bank.
        var bankSaps = audit.Bosses
            .Where(x => x.SoundBank != null && x.Sap != null)
            .ToDictionary(x => x.SoundBank!.Value, x => x.Sap!.Value);
        // Expected slot counts are not measurements
        int? Measured(int sap) => audit.CountsAreExpected ? null : audit.SlotCounts.GetValueOrDefault(sap);

        return new TyrantSapCheck(new[] { 0x2A, 0x2B, 0x2C }.Select(id =>
        {
            var boss = audit.Bosses.Single(x => x.Id == id);
            var banks = (rooms.Bosses.SingleOrDefault(x => x.Id == id)?.Banks ?? [])
                .Select(x => bankSaps.TryGetValue(x.Number, out var sap)
                    ? new TyrantBank(x.Number, sap, Measured(sap))
                    : new TyrantBank(x.Number, null, null))
                .ToArray();
            // Bank 0 is muted, so it says nothing about the sap
            var heard = banks.Where(x => x.Number != 0).ToArray();
            var verdict =
                heard.Any(x => x.SlotCount != null && x.Sap != boss.Sap) ? SapVerdict.Contradicted :
                heard.Length != 0 && heard.All(x => x.SlotCount != null) ? SapVerdict.Confirmed :
                SapVerdict.NotMeasured;
            var written = boss.Written.SingleOrDefault(x => x.Sap == boss.Sap)?.Written ?? [];
            return new Tyrant(id, boss.Name, boss.Sap, written, banks, verdict);
        }).ToArray());
    }

    /// <summary>A section to append to the sound audit report.</summary>
    public string ToMarkdown()
    {
        var text = new StringBuilder();
        void Line(string line = "") => text.Append(line).Append('\n');

        Line();
        Line("## Tyrant sap check");
        Line();
        Line("See [tyrant-sap-check.md](tyrant-sap-check.md) for how to read the verdicts.");
        Line();
        Line("| ID | Boss | Banks in rooms | Sap each bank loads | Measured slots against [NOOT] skin | Verdict |");
        Line("|---|---|---|---|---|---|");
        foreach (var tyrant in Tyrants)
        {
            var banks = tyrant.Banks.Count == 0 ? "none" : string.Join(", ", tyrant.Banks.Select(x => x.Number));
            var saps = tyrant.Banks.Count == 0
                ? "unknown"
                : string.Join("; ", tyrant.Banks.Select(x =>
                    $"{x.Number}: {(x.Number == 0 ? "muted" : x.Sap is int sap ? Report.SapName(sap) : "unknown")}"));
            var measured = tyrant.Banks
                .Where(x => x.SlotCount != null)
                .DistinctBy(x => x.Sap)
                .Select(x => Compare(x.Sap!.Value, x.SlotCount!.Value, tyrant.Written))
                .ToArray();
            var slots = measured.Length == 0 ? "not measured" : string.Join("; ", measured);
            var verdict = tyrant.Verdict switch
            {
                SapVerdict.Confirmed => "confirmed",
                SapVerdict.Contradicted => "contradicted: points to " + string.Join(", ", tyrant.Banks
                    .Where(x => x.SlotCount != null && x.Sap != tyrant.Guess)
                    .Select(x => Report.SapName(x.Sap!.Value))
                    .Distinct()),
                _ => "not measured"
            };
            Line($"| 0x{tyrant.Id:X2} | {tyrant.Name} | {banks} | {saps} | {slots} | {verdict} |");
        }
        return text.ToString();
    }

    private static string Compare(int sap, int count, IReadOnlyList<int> written)
    {
        var unwritten = SoundAudit.Unreplaced(count, written);
        var extra = written.Where(x => x >= count).ToArray();
        return $"{Report.SapName(sap)}: {count} slots, skin writes {Report.Ranges(written)}, " +
            $"unwritten {Report.Ranges(unwritten)}, not in sap {Report.Ranges(extra)}";
    }
}
