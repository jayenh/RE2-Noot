using System.Text;

namespace NootSoundAudit;

public static class RoomBankReport
{
    private const int ExampleRooms = 5;

    public static string ToMarkdown(RoomBankAudit audit)
    {
        var text = new StringBuilder();
        void Line(string line = "") => text.Append(line).Append('\n');

        Line("# Room zombie sound banks");
        Line();
        Line($"Rooms read: {audit.RoomsRead}. **NO SAP** marks a bank that no [NOOT] zombie skin replaces. Bank 0 is muted.");
        Line();
        Line("| ID | Zombie | Sound banks | Opcodes | Example rooms |");
        Line("|---|---|---|---|---|");
        foreach (var zombie in audit.Zombies)
        {
            var banks = zombie.Banks.Count == 0
                ? "none"
                : string.Join(", ", zombie.Banks.Select(x => $"{x.Number} (x{x.Opcodes}){(x.Flagged ? " **NO SAP**" : "")}"));
            var rooms = zombie.Banks.Count == 0
                ? "none"
                : string.Join("; ", zombie.Banks.Select(x => $"{x.Number}: {string.Join(", ", x.Rooms.Take(ExampleRooms))}"));
            Line($"| 0x{zombie.Id:X2} | {zombie.Name} | {banks} | {zombie.Banks.Sum(x => x.Opcodes)} | {rooms} |");
        }
        if (audit.Zombies.Any(x => x.Banks.Any(b => b.Number == 5)))
        {
            Line();
            Line("Noot mode changes bank 5 to bank 9 in every room, so bank 5 is not heard there.");
        }
        if (audit.Unreadable.Count != 0)
        {
            Line();
            Line($"Rooms that could not be read: {string.Join(", ", audit.Unreadable)}.");
        }
        return text.ToString();
    }
}
