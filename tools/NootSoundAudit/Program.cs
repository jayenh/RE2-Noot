using NootSoundAudit;

string? gameDir = null;
string? outFile = null;
var roomBanks = false;
for (var i = 0; i < args.Length; i++)
{
    if (args[i] == "--game-dir" && i + 1 < args.Length)
        gameDir = Path.GetFullPath(args[++i]);
    else if (args[i] == "--out" && i + 1 < args.Length)
        outFile = Path.GetFullPath(args[++i]);
    else if (args[i] == "--room-banks")
        roomBanks = true;
    else
    {
        Console.Error.WriteLine("Usage: NootSoundAudit [--game-dir <path>] [--out <file>] [--room-banks]");
        return 1;
    }
}
if (roomBanks && gameDir == null)
{
    Console.Error.WriteLine("--room-banks needs --game-dir <path>.");
    return 1;
}

// The repository supplies the [NOOT] datapack, so look for it above here or the tool.
var repoRoot = new[] { Directory.GetCurrentDirectory(), AppContext.BaseDirectory }
    .Select(start =>
    {
        var directory = new DirectoryInfo(start);
        while (directory != null && !File.Exists(Path.Combine(directory.FullName, "biorand.sln")))
            directory = directory.Parent;
        return directory?.FullName;
    })
    .FirstOrDefault(x => x != null);
if (repoRoot == null)
{
    Console.Error.WriteLine("Run this from inside the repository.");
    return 1;
}

var emdDirectory = Path.Combine(repoRoot, "Noot Files", "DATAPACKS", "NootEdition", "data", "re2", "emd");
string report;
if (roomBanks)
{
    report = RoomBankReport.ToMarkdown(RoomBankAudit.Create(emdDirectory, gameDir!));
}
else
{
    // Boss counts are only lower bounds, so they are kept apart from the zombie table the build reads.
    var expectedSlots = new[] { "zombie-sap-slots.json", "boss-sap-slots.json" }
        .SelectMany(x => SoundAudit.ReadExpectedSlots(Path.Combine(repoRoot, "tools", "noot", x)))
        .ToDictionary(x => x.Key, x => x.Value);
    var audit = SoundAudit.Create(
        emdDirectory,
        gameDir,
        expectedSlots,
        CreatureTable.Read(Path.Combine(repoRoot, "tools", "noot", "creature-sound-banks.json")));
    var bossRooms = BossRoomAudit.Create(gameDir);
    report = Report.ToMarkdown(audit);
    report += BossRoomReport.ToMarkdown(bossRooms);
    report += TyrantSapCheck.Create(audit, bossRooms).ToMarkdown();
}
if (outFile == null)
{
    Console.Write(report);
}
else
{
    Directory.CreateDirectory(Path.GetDirectoryName(outFile)!);
    File.WriteAllText(outFile, report);
    Console.WriteLine($"Wrote {outFile}");
}
return 0;
