using System.Reflection;
using System.Text.RegularExpressions;

namespace NootInventory;

public sealed record EnemyEntry(
    int Id,
    string? Name,
    int SapNumber,
    EnemyModel? Model,
    IReadOnlyList<(string Source, bool SameSkeleton)> OtherSources);

public sealed record Inventory(
    bool FromGameDir,
    IReadOnlyList<EnemyEntry> Enemies,
    IReadOnlyList<SkeletonGroup> Groups,
    EnemyModel Pingu)
{
    public const int FirstId = 0x10;
    public const int LastId = 0x3F;
    public const string ReferenceDirectory = "Christmas Files/DATAPACKS/XmasEdition/data/re2/emd";
    public const string PinguPath = ReferenceDirectory + "/[XMAS] Pingu/EM020.EMD";

    /// <summary>Named creatures that have no model to read.</summary>
    public IEnumerable<EnemyEntry> Missing => Enemies.Where(x => x.Name != null && x.Model == null);

    public static Inventory Create(string repoRoot, string? gameDir = null)
    {
        var sources = gameDir == null ? FindReferenceModels(repoRoot) : FindGameModels(gameDir);
        var root = gameDir ?? repoRoot;
        var helper = new EnemyHelper();

        var enemies = new List<EnemyEntry>();
        for (var id = FirstId; id <= LastId; id++)
        {
            var models = sources.TryGetValue(id, out var paths)
                ? paths.Select(x => EnemyModel.Read(x, Relative(root, x))).ToArray()
                : [];
            var model = models.FirstOrDefault();
            var others = models
                .Skip(1)
                .Select(x => (x.Source, x.Skeleton.Equals(model!.Skeleton)))
                .ToList();
            // The Pingu dog is left out of the ID records, but is worth listing.
            if (gameDir == null && id == 0x20 && model != null)
            {
                var reference = EnemyModel.Read(Path.Combine(repoRoot, PinguPath), PinguPath);
                others.Add((PinguPath, reference.Skeleton.Equals(model.Skeleton)));
            }
            enemies.Add(new EnemyEntry(id, helper.GetName((byte)id), helper.GetSapNumber((byte)id), model, others));
        }

        var groups = Skeleton.Group(enemies
            .Where(x => x.Model != null)
            .Select(x => (x.Id, x.Model!.Skeleton)));
        var pingu = EnemyModel.Read(Path.Combine(repoRoot, PinguPath), PinguPath);
        return new Inventory(gameDir != null, enemies, groups, pingu);
    }

    private static string Relative(string root, string path) =>
        Path.GetRelativePath(root, path).Replace('\\', '/');

    /// <summary>EM0xx.EMD files in the Christmas skins, other than Pingu.</summary>
    private static Dictionary<int, string[]> FindReferenceModels(string repoRoot)
    {
        var directory = Path.Combine(repoRoot, ReferenceDirectory);
        var files = Directory.EnumerateDirectories(directory)
            .Where(x => Path.GetFileName(x) != "[XMAS] Pingu")
            .SelectMany(Directory.EnumerateFiles);
        return ById(files, "^em0([0-9a-f]{2})\\.emd$");
    }

    /// <summary>pl0/emd0 (Leon) then pl1/emd1 (Claire), in the install or its data folder.</summary>
    private static Dictionary<int, string[]> FindGameModels(string gameDir)
    {
        var files = new List<string>();
        foreach (var data in new[] { gameDir }.Concat(Children(gameDir, "data")))
        {
            foreach (var player in new[] { "0", "1" })
            {
                files.AddRange(Children(data, "pl" + player)
                    .SelectMany(x => Children(x, "emd" + player))
                    .SelectMany(Directory.EnumerateFiles));
            }
        }

        var result = ById(files, "^em[01]([0-9a-f]{2})\\.emd$");
        if (result.Count == 0)
            throw new DirectoryNotFoundException("No enemy EMDs found in pl0/emd0 or pl1/emd1 of the game directory.");
        return result;
    }

    // Game installs differ in letter case, which matters on Linux.
    private static IEnumerable<string> Children(string directory, string name) =>
        Directory.EnumerateDirectories(directory)
            .Where(x => Path.GetFileName(x).Equals(name, StringComparison.OrdinalIgnoreCase));

    private static Dictionary<int, string[]> ById(IEnumerable<string> files, string pattern)
    {
        var regex = new Regex(pattern, RegexOptions.IgnoreCase);
        return files
            .Select(x => (Path: x, Match: regex.Match(Path.GetFileName(x))))
            .Where(x => x.Match.Success)
            .GroupBy(x => Convert.ToInt32(x.Match.Groups[1].Value, 16), x => x.Path)
            .ToDictionary(x => x.Key, x => x.Order(StringComparer.Ordinal).ToArray());
    }

    /// <summary>The randomiser's enemy helper is internal, so it is called by reflection.</summary>
    private sealed class EnemyHelper
    {
        private readonly object _instance;

        public EnemyHelper()
        {
            var type = Assembly.Load("IntelOrca.Biohazard.BioRand")
                .GetType("IntelOrca.Biohazard.BioRand.RE2.Re2EnemyHelper", true)!;
            _instance = Activator.CreateInstance(type)!;
        }

        public string? GetName(byte id)
        {
            var name = ((string)Call("GetEnemyName", id)).Trim();
            // Unnamed IDs come back as just the hex number.
            return name == id.ToString("X2") ? null : name;
        }

        public int GetSapNumber(byte id) => (byte)Call("GetEnemySapNumber", id);

        private object Call(string method, byte id) =>
            _instance.GetType().GetMethod(method)!.Invoke(_instance, [id])!;
    }
}
