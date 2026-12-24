using System.Text;

namespace NootSoundAudit;

public static class BossRoomReport
{
    /// <summary>A section to append to the sound audit report.</summary>
    public static string ToMarkdown(BossRoomAudit audit)
    {
        var text = new StringBuilder();
        void Line(string line = "") => text.Append(line).Append('\n');
        static string BankName(BossBank bank) => $"{bank.Number}{(bank.Flagged ? " **NO SAP**" : "")}";

        Line();
        Line("## Boss room banks");
        Line();
        if (audit.Skipped != null)
        {
            Line($"Boss room scan skipped: {audit.Skipped}");
            return text.ToString();
        }
        Line($"Rooms read: {audit.RoomsRead}. **NO SAP** marks a bank that has no [NOOT] sap. Bank 0 is muted.");
        Line();
        Line("| ID | Boss | Distinct banks |");
        Line("|---|---|---|");
        foreach (var boss in audit.Bosses)
        {
            var banks = boss.Banks.Count == 0 ? "none" : string.Join(", ", boss.Banks.Select(BankName));
            Line($"| 0x{boss.Id:X2} | {boss.Name} | {banks} |");
        }
        if (audit.Bosses.Any(x => x.Uses.Count != 0))
        {
            Line();
            Line("A room script holds both scenarios, so the scan does not know whether a boss is in A or B.");
            Line();
            Line("| ID | Boss | Room | Player | Bank |");
            Line("|---|---|---|---|---|");
            foreach (var boss in audit.Bosses)
            {
                foreach (var use in boss.Uses)
                {
                    var bank = boss.Banks.Single(x => x.Number == use.SoundBank);
                    Line($"| 0x{boss.Id:X2} | {boss.Name} | {use.Room} | {(use.Player == 0 ? "Leon" : "Claire")} | {BankName(bank)} |");
                }
            }
        }
        if (audit.Unreadable.Count != 0)
        {
            Line();
            Line($"Rooms that could not be read: {string.Join(", ", audit.Unreadable)}.");
        }
        return text.ToString();
    }
}
