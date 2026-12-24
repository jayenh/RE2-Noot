using NootSoundAudit;

string? gameDir = null;
string? outFile = null;
for (var i = 0; i < args.Length; i++)
{
    if (args[i] == "--game-dir" && i + 1 < args.Length)
        gameDir = Path.GetFullPath(args[++i]);
    else if (args[i] == "--out" && i + 1 < args.Length)
        outFile = Path.GetFullPath(args[++i]);
    else
    {
        Console.Error.WriteLine("Usage: NootSoundAudit [--game-dir <path>] [--out <file>]");
        return 1;
    }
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
var report = Report.ToMarkdown(SoundAudit.Create(
    emdDirectory,
    gameDir,
    SoundAudit.ReadExpectedSlots(Path.Combine(repoRoot, "tools", "noot", "zombie-sap-slots.json")),
    CreatureTable.Read(Path.Combine(repoRoot, "tools", "noot", "creature-sound-banks.json"))));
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
