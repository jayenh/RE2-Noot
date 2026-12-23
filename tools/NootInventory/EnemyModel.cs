using System.Buffers.Binary;
using IntelOrca.Biohazard;
using IntelOrca.Biohazard.Model;

namespace NootInventory;

public sealed record BoundingSize(int X, int Y, int Z);

public sealed record TimInfo(int Width, int Height, int BitsPerPixel);

public sealed record EnemyModel(
    string Source,
    Skeleton Skeleton,
    IReadOnlyList<int> AnimationsPerSet,
    BoundingSize? BoundingSize,
    TimInfo? Tim)
{
    public int AnimationCount => AnimationsPerSet.Sum();

    public static EnemyModel Read(string emdPath, string source)
    {
        var emd = new EmdFile(BioVersion.Biohazard2, emdPath);

        // An RE2 EMD has three animation / armature pairs. Some armatures only hold
        // key frames, so take the hierarchy from the first one that lists bones.
        var emr = Enumerable.Range(0, 3)
            .Select(emd.GetEmr)
            .FirstOrDefault(x => x.Data.Length >= 8 && x.NumArmatures > 0);
        var children = Enumerable.Range(0, emr?.NumParts ?? 0)
            .Select(i => (IReadOnlyList<int>)emr!.GetArmatureParts(i).ToArray().Select(x => (int)x).ToArray())
            .ToArray();
        var animations = Enumerable.Range(0, 3)
            .Select(i => emd.GetEdd(i).AnimationCount)
            .ToArray();

        return new EnemyModel(
            source,
            Skeleton.FromChildren(children),
            animations,
            emr == null ? null : Measure((Md1)emd.GetMesh(0), emr),
            ReadTim(emdPath));
    }

    /// <summary>Extent of the mesh with each part placed on its bone, ignoring animation.</summary>
    private static BoundingSize? Measure(Md1 mesh, Emr emr)
    {
        var points = new List<(int X, int Y, int Z)>();
        var objects = mesh.Objects.ToArray();
        // Each part is a triangle object followed by a quad object. Parts without
        // a bone (e.g. spare limbs) are not measured.
        for (var i = 0; i < objects.Length && i / 2 < emr.NumParts; i++)
        {
            var origin = emr.GetFinalPosition(i / 2);
            foreach (var v in mesh.GetPositionData(objects[i]))
                points.Add((origin.x + v.x, origin.y + v.y, origin.z + v.z));
        }
        if (points.Count == 0)
            return null;

        return new BoundingSize(
            points.Max(p => p.X) - points.Min(p => p.X),
            points.Max(p => p.Y) - points.Min(p => p.Y),
            points.Max(p => p.Z) - points.Min(p => p.Z));
    }

    /// <summary>Reads the TIM stored next to the EMD, if there is one.</summary>
    private static TimInfo? ReadTim(string emdPath)
    {
        var name = Path.GetFileNameWithoutExtension(emdPath) + ".tim";
        var path = Directory.EnumerateFiles(Path.GetDirectoryName(emdPath)!)
            .FirstOrDefault(x => Path.GetFileName(x).Equals(name, StringComparison.OrdinalIgnoreCase));
        if (path == null)
            return null;

        var bytes = File.ReadAllBytes(path);
        var tim = new TimFile(bytes);
        var bpp = (BinaryPrimitives.ReadUInt32LittleEndian(bytes.AsSpan(4)) & 3) switch
        {
            0 => 4,
            1 => 8,
            2 => 16,
            _ => 24
        };
        return new TimInfo(tim.Width, tim.Height, bpp);
    }
}
