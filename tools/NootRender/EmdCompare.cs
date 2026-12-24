using System.Buffers.Binary;
using System.Text.RegularExpressions;
using IntelOrca.Biohazard;
using IntelOrca.Biohazard.Model;

namespace NootRender;

public enum Verdict
{
    Expected,
    Unexpected,
    Error
}

/// <param name="Section">header, morph, edd0 to edd2, emr0 to emr2 or mesh.</param>
/// <param name="Index">The mesh part, or the animation in an edd section, or null.</param>
/// <param name="Reference">The reference's count, or null if it has none or for an error.</param>
/// <param name="Skin">The skin's count, or null if it has none or for an error.</param>
public sealed record Difference(
    string Section, int? Index, string What, int? Reference, int? Skin, Verdict Verdict, string Message);

/// <summary>A boss skin and the EMD that the fitter builds it from.</summary>
public sealed record BossReference(int Id, string Skin, string Reference);

/// <summary>Compares the sizes and counts of a skin's EMD with those of the EMD it was fitted to.</summary>
public static partial class EmdCompare
{
    /// <summary>
    /// The boss skins and their references, as full paths, read from the script that builds them.
    /// </summary>
    public static IReadOnlyList<BossReference> Bosses(string repository)
    {
        var script = File.ReadAllText(Path.Combine(repository, "tools", "noot", "build-bosses.sh"));
        var folders = FolderLine().Matches(script).ToDictionary(x => x.Groups[1].Value, x => x.Groups[2].Value);
        return FitLine().Matches(script)
            .Select(x =>
            {
                var id = Convert.ToInt32(x.Groups[2].Value, 16);
                return new BossReference(
                    id,
                    Path.GetFullPath(Path.Combine(repository, folders["noot"], $"[NOOT] Pingu {x.Groups[1].Value}", $"EM0{id:X2}.EMD")),
                    Path.GetFullPath(Path.Combine(repository, folders["xmas"], x.Groups[3].Value)));
            })
            .ToArray();
    }

    /// <summary>
    /// The creature skins and their references, as <see cref="Bosses"/>. Empty without their script.
    /// </summary>
    public static IReadOnlyList<BossReference> Creatures(string repository)
    {
        var path = Path.Combine(repository, "tools", "noot", "build-creatures.sh");
        if (!File.Exists(path))
            return [];

        var script = File.ReadAllText(path);
        var folders = FolderLine().Matches(script).ToDictionary(x => x.Groups[1].Value, x => x.Groups[2].Value);
        return CreatureFitLine().Matches(script)
            .Select(x =>
            {
                var id = Convert.ToInt32(x.Groups[2].Value, 16);
                return new BossReference(
                    id,
                    Path.GetFullPath(Path.Combine(repository, folders["noot"], $"[NOOT] Pingu {x.Groups[1].Value}", $"EM0{id:X2}.EMD")),
                    Path.GetFullPath(Path.Combine(repository, folders["xmas"], x.Groups[3].Value)));
            })
            .ToArray();
    }

    /// <summary>The bytes of an EMD's mesh section, or null if it cannot be found.</summary>
    public static int? MeshBytes(string path) =>
        EmdStructure.ReadSections(File.ReadAllBytes(path), [])[Array.IndexOf(EmdStructure.SectionNames.ToArray(), "mesh")]?.Length;

    [GeneratedRegex("""^(xmas|noot)="([^"]*)"\r?$""", RegexOptions.Multiline)]
    private static partial Regex FolderLine();

    [GeneratedRegex("""^(?:fit \w+|christmas) "([^"]*)" ([0-9A-Fa-f]{2}) "([^"]*)"\r?$""", RegexOptions.Multiline)]
    private static partial Regex FitLine();

    [GeneratedRegex("""^fit (\w+) ([0-9A-Fa-f]{2}) "([^"]*)"(?: "[^"]*")?\r?$""", RegexOptions.Multiline)]
    private static partial Regex CreatureFitLine();

    public static IReadOnlyList<Difference> Compare(string referencePath, string skinPath) =>
        Compare(File.ReadAllBytes(referencePath), File.ReadAllBytes(skinPath));

    /// <summary>
    /// Every count that differs, and every morph that does not fit the skin's mesh. Only the
    /// mesh's size, vertices and polygons are expected to differ.
    /// </summary>
    public static IReadOnlyList<Difference> Compare(byte[] reference, byte[] skin)
    {
        var differences = new List<Difference>();
        var before = Count(reference, "reference", differences);
        var after = Count(skin, "skin", differences);

        foreach (var key in before.Keys.Union(after.Keys))
        {
            int? was = before.TryGetValue(key, out var a) ? a : null;
            int? now = after.TryGetValue(key, out var b) ? b : null;
            if (was == now)
                continue;

            var (section, index, what) = key;
            var expected = section == "mesh" && what is "bytes" or "vertices" or "triangles" or "quads"
                && was != null && now != null;
            var where = index == null ? section : $"{section} {(section == "mesh" || section == "morph" ? "part" : "animation")} {index}";
            differences.Add(new(section, index, what, was, now, expected ? Verdict.Expected : Verdict.Unexpected,
                $"{where}: {what} is {now?.ToString() ?? "missing"}, and {was?.ToString() ?? "missing"} in the reference."));
        }

        // The validator lets a part of one vertex pass, but in a skin of ours it is a fault.
        differences.AddRange(EmdStructure.Validate(skin)
            .Where(x => x.Check == "morph-reference")
            .Select(x => new Difference(x.Section, x.Part, x.Check, null, null, Verdict.Error, x.Message)));
        return differences;
    }

    private static Dictionary<(string Section, int? Index, string What), int> Count(
        byte[] data, string file, List<Difference> differences)
    {
        var counts = new Dictionary<(string, int?, string), int>();
        if (data.Length >= 8)
            counts[("header", null, "sections")] = BinaryPrimitives.ReadInt32LittleEndian(data.AsSpan(4));

        // The validator reports why a section cannot be found.
        var sections = EmdStructure.ReadSections(data, []);
        for (var i = 0; i < sections.Length; i++)
        {
            var name = EmdStructure.SectionNames[i];
            void Unreadable(string why) => differences.Add(
                new(name, null, "unreadable", null, null, Verdict.Error, $"The {file}'s {name} could not be read{why}."));

            if (sections[i] is not { } section)
            {
                Unreadable("");
                continue;
            }
            counts[(name, null, "bytes")] = section.Length;
            try
            {
                Action<int?, string, int> add = (index, what, value) => counts[(name, index, what)] = value;
                if (name == "mesh")
                    CountMesh(section, add);
                else if (name == "morph")
                    CountMorph(section, add);
                else if (name.StartsWith("edd", StringComparison.Ordinal))
                    CountAnimations(section, add);
                else
                    CountBones(section, add);
            }
            catch (Exception ex)
            {
                Unreadable($": {ex.Message}");
            }
        }
        return counts;
    }

    private static void CountMesh(byte[] data, Action<int?, string, int> add)
    {
        var md1 = new Md1(data);
        var objects = BinaryPrimitives.ReadInt32LittleEndian(data.AsSpan(8));
        add(null, "parts", objects / 2);
        // Each part is an object of triangles and then one of quads, with the same vertices.
        for (var i = 0; i < objects; i++)
        {
            var obj = md1.Objects[i];
            if (i % 2 == 0)
                add(i / 2, "vertices", obj.vtx_count);
            add(i / 2, i % 2 == 0 ? "triangles" : "quads", obj.pri_count);
        }
    }

    private static void CountMorph(byte[] data, Action<int?, string, int> add)
    {
        if (data.Length < 12)
            return;

        var mask = BinaryPrimitives.ReadInt32LittleEndian(data);
        add(null, "part mask", mask);
        add(null, "bone position bytes", BinaryPrimitives.ReadInt32LittleEndian(data.AsSpan(8)));
        foreach (var (part, _, length, sets) in EmdStructure.MorphRecords(data))
        {
            if (sets < 0)
                throw new InvalidDataException($"The record for part {part} is not inside the section");
            add(part, "sets", sets + 1);
            add(part, "vertices", length / 6);
        }
    }

    private static void CountAnimations(byte[] data, Action<int?, string, int> add)
    {
        var edd = new Edd1(BioVersion.Biohazard2, data);
        add(null, "animations", edd.AnimationCount);
        for (var i = 0; i < edd.AnimationCount; i++)
            add(i, "frames", edd.Animations[i].Count);
    }

    private static void CountBones(byte[] data, Action<int?, string, int> add)
    {
        if (data.Length < 8)
            return;

        var emr = new Emr(BioVersion.Biohazard2, data);
        add(null, "bones", emr.NumParts);
        add(null, "key frame bytes", emr.KeyFrameSize);
        if (emr.KeyFrameSize != 0)
            add(null, "key frames", Math.Max(0, data.Length - emr.KeyFrameOffset) / emr.KeyFrameSize);
    }
}
