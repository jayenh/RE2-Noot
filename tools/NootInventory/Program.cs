using NootInventory;

string? gameDir = null;
string? outDir = null;
for (var i = 0; i < args.Length; i++)
{
    if (args[i] == "--game-dir" && i + 1 < args.Length)
        gameDir = Path.GetFullPath(args[++i]);
    else if (args[i] == "--out" && i + 1 < args.Length)
        outDir = Path.GetFullPath(args[++i]);
    else
    {
        Console.Error.WriteLine("Usage: NootInventory [--game-dir <path>] [--out <directory>]");
        return 1;
    }
}

// The repository supplies the reference models, so look for it above here or the tool.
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

var inventory = Inventory.Create(repoRoot, gameDir);

// A game install's report does not replace the committed one unless asked to.
outDir ??= Path.Combine(repoRoot, "docs", "noot", gameDir == null ? "" : "game");
Directory.CreateDirectory(outDir);
File.WriteAllText(Path.Combine(outDir, Report.JsonFileName), Report.ToJson(inventory));
File.WriteAllText(Path.Combine(outDir, Report.MarkdownFileName), Report.ToMarkdown(inventory));
Console.WriteLine($"Wrote {Report.JsonFileName} and {Report.MarkdownFileName} to {outDir}");
return 0;
