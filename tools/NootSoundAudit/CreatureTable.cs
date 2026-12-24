using System.Text.Json;

namespace NootSoundAudit;

/// <summary>
/// The creatures on one sound bank. <see cref="Bank"/> is null where the code sets none.
/// <see cref="Saps"/> are the saps the bank is expected to use, empty if not known.
/// </summary>
public sealed record CreatureBankEntry(int? Bank, IReadOnlyList<byte> Ids, IReadOnlyList<int> Saps);

/// <summary>
/// The expected bank to sap and slot count table, tools/noot/creature-sound-banks.json.
/// Bosses are not in it, and zombies have their own zombie-sap-slots.json.
/// </summary>
public sealed record CreatureTable(IReadOnlyList<CreatureBankEntry> Banks, IReadOnlyDictionary<int, int> Slots)
{
    public static CreatureTable Read(string path)
    {
        using var json = JsonDocument.Parse(File.ReadAllText(path));
        var banks = json.RootElement.GetProperty("banks").EnumerateArray()
            .Select(x => new CreatureBankEntry(
                x.GetProperty("bank") is { ValueKind: JsonValueKind.Number } bank ? bank.GetInt32() : null,
                x.GetProperty("ids").EnumerateArray().Select(id => id.GetByte()).ToArray(),
                x.GetProperty("saps").EnumerateArray().Select(sap => sap.GetInt32()).ToArray()))
            .ToArray();
        var slots = json.RootElement.GetProperty("saps").EnumerateObject().ToDictionary(
            x => int.Parse(x.Name.AsSpan("enemy".Length)),
            x => x.Value.GetProperty("slots").GetInt32());
        return new CreatureTable(banks, slots);
    }
}
