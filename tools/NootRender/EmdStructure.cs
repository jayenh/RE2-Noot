using System.Buffers.Binary;
using System.Numerics;
using IntelOrca.Biohazard;
using IntelOrca.Biohazard.Model;

namespace NootRender;

public enum Severity
{
    Error,
    Warning
}

/// <param name="Check">offset, mesh, polygon-index, morph-reference or bone-count.</param>
/// <param name="Section">header, morph, edd0 to edd2, emr0 to emr2 or mesh.</param>
/// <param name="Part">The mesh part, or null if the finding is not about one.</param>
public sealed record Finding(string Check, string Section, int? Part, string Message, Severity Severity);

/// <summary>
/// Looks for structural errors in an RE2 EMD without running the game. The directory is read here,
/// as <see cref="EmdFile"/> stops at the first fault; the sections are read with the same classes
/// as the fitter uses, after checking that what they are asked for is there.
/// </summary>
public static class EmdStructure
{
    // Every offset in every EMD of the Christmas pack is a multiple of this.
    private const int Alignment = 4;

    // The third animation set can be the player's, for when the creature grabs them.
    private const int PlayerBones = 15;

    internal static readonly string[] SectionNames = ["morph", "edd0", "emr0", "edd1", "emr1", "edd2", "emr2", "mesh"];

    public static IReadOnlyList<Finding> Validate(string path) => Validate(File.ReadAllBytes(path));

    public static IReadOnlyList<Finding> Validate(byte[] data)
    {
        var findings = new List<Finding>();
        var sections = ReadSections(data, findings);

        // A fault that was not foreseen is reported too, and the other sections are still checked.
        T? Try<T>(string check, string section, Func<T> read)
        {
            try
            {
                return read();
            }
            catch (Exception ex)
            {
                findings.Add(new(check, section, null, $"Could not be read: {ex.Message}", Severity.Error));
                return default;
            }
        }

        var vertices = sections[7] is { } mesh ? Try("mesh", "mesh", () => CheckMesh(mesh, findings)) : null;

        var bones = Try<int?>("bone-count", "emr0", () => CheckAnimations(sections, findings));
        if (bones > vertices?.Length)
        {
            findings.Add(new("bone-count", "mesh", null,
                $"There are {bones} bones but only {vertices.Length} mesh parts.", Severity.Error));
        }

        if (sections[0] is { } morph)
            Try("morph-reference", "morph", () => { CheckMorph(morph, vertices, bones, findings); return true; });

        return findings;
    }

    /// <summary>The bytes of each section, or null for one that cannot be found.</summary>
    internal static byte[]?[] ReadSections(byte[] data, List<Finding> findings)
    {
        var sections = new byte[]?[SectionNames.Length];
        void Add(string message, Severity severity = Severity.Error) =>
            findings.Add(new("offset", "header", null, message, severity));

        if (data.Length < 8)
        {
            Add($"The file is only {data.Length} bytes long.");
            return sections;
        }

        var directory = Int(data, 0);
        var count = Int(data, 4);
        if (count != SectionNames.Length)
        {
            Add($"There are {count} sections, but an RE2 EMD has {SectionNames.Length}.");
            return sections;
        }
        if (directory < 8 || directory > data.Length - count * 4)
        {
            Add($"The directory at {directory} is not inside the file of {data.Length} bytes.");
            return sections;
        }
        if (directory % Alignment != 0)
            Add($"The directory offset {directory} is not {Alignment}-byte aligned.");
        if (directory + count * 4 != data.Length)
            Add($"There are {data.Length - directory - count * 4} bytes after the directory.", Severity.Warning);

        var offsets = Enumerable.Range(0, count).Select(i => Int(data, directory + i * 4)).ToArray();
        var previous = 8;
        for (var i = 0; i < count; i++)
        {
            var (name, offset) = (SectionNames[i], offsets[i]);
            void Fault(string message) => findings.Add(new("offset", name, null, message, Severity.Error));

            if (offset < 0 || offset > directory)
            {
                Fault($"The offset {offset} is outside the sections, which end at {directory} in a file of {data.Length} bytes.");
                continue;
            }
            if (offset % Alignment != 0)
                Fault($"The offset {offset} is not {Alignment}-byte aligned.");
            // Each section runs to the next, so one that starts early overlaps the one before.
            if (offset < previous)
                Fault($"The offset {offset} overlaps what comes before it, which reaches {previous}.");
            previous = Math.Max(previous, offset);

            var end = offsets.Where(x => x > offset && x < directory).Append(directory).Min();
            sections[i] = data[offset..end];
        }
        return sections;
    }

    /// <summary>The number of vertices in each mesh part, or null if the parts cannot be listed.</summary>
    private static int[]? CheckMesh(byte[] data, List<Finding> findings)
    {
        void Add(string check, int? part, string message) =>
            findings.Add(new(check, "mesh", part, message, Severity.Error));

        var objectCount = data.Length >= 12 ? Int(data, 8) : -1;
        if (objectCount < 0 || objectCount % 2 != 0 || objectCount > (data.Length - 12) / 28)
        {
            Add("mesh", null, "The section does not hold a list of triangle and quad objects.");
            return null;
        }

        var md1 = new Md1(data);
        var vertices = new int[objectCount / 2];
        for (var i = 0; i < objectCount; i++)
        {
            var part = i / 2;
            var quads = i % 2 != 0;
            var obj = md1.Objects[i];
            if (!quads)
                vertices[part] = Math.Max(0, obj.vtx_count);
            else if (obj.vtx_count != vertices[part])
            {
                Add("mesh", part, $"The quads have {obj.vtx_count} vertices and the triangles {vertices[part]}.");
                vertices[part] = Math.Max(0, Math.Min(vertices[part], obj.vtx_count));
            }

            bool Fits(string what, int offset, int count, int size)
            {
                if (offset >= 0 && count >= 0 && 12 + offset + (long)count * size <= data.Length)
                    return true;
                Add("mesh", part, $"The {what} ({count} at {offset}) are not inside the section.");
                return false;
            }

            var positionsFit = Fits("vertices", obj.vtx_offset, obj.vtx_count, 8);
            var normalsFit = Fits("normals", obj.nor_offset, obj.nor_count, 8);
            var kind = quads ? "quad" : "triangle";
            if (!positionsFit || !normalsFit || !Fits(kind + "s", obj.pri_offset, obj.pri_count, quads ? 16 : 12))
                continue;

            void Check(int polygon, string what, int count, params int[] indices)
            {
                foreach (var index in indices.Where(x => x >= count).Distinct())
                {
                    Add("polygon-index", part,
                        $"The {kind} {polygon} uses {what} {index}, but the part has {count}.");
                }
            }

            if (quads)
            {
                var polygons = md1.GetQuads(obj);
                for (var n = 0; n < polygons.Length; n++)
                {
                    var p = polygons[n];
                    Check(n, "vertex", obj.vtx_count, p.v0, p.v1, p.v2, p.v3);
                    Check(n, "normal", obj.nor_count, p.n0, p.n1, p.n2, p.n3);
                }
            }
            else
            {
                var polygons = md1.GetTriangles(obj);
                for (var n = 0; n < polygons.Length; n++)
                {
                    var p = polygons[n];
                    Check(n, "vertex", obj.vtx_count, p.v0, p.v1, p.v2);
                    Check(n, "normal", obj.nor_count, p.n0, p.n1, p.n2);
                }
            }
        }
        return vertices;
    }

    /// <summary>The skeleton's number of bones, or null if there is no skeleton.</summary>
    private static int? CheckAnimations(byte[]?[] sections, List<Finding> findings)
    {
        void Add(string section, string message, Severity severity = Severity.Error) =>
            findings.Add(new("bone-count", section, null, message, severity));

        var emrs = Enumerable.Range(0, 3)
            .Select(i => sections[2 + i * 2] is { Length: >= 8 } x ? new Emr(BioVersion.Biohazard2, x) : null)
            .ToArray();
        // Some armatures only hold key frames. The skeleton is the first that lists bones.
        int? bones = emrs.FirstOrDefault(x => x != null && x.KeyFrameOffset > 8 && x.NumParts > 0)?.NumParts;
        if (bones == null)
            Add("emr0", "There is no skeleton.");

        for (var set = 0; set < 3; set++)
        {
            var emrName = $"emr{set}";
            var keyFrames = 0;
            if (emrs[set] is { KeyFrameSize: > 0 } emr)
            {
                if (bones != null && emr.NumParts != bones && !(set == 2 && emr.NumParts == PlayerBones))
                    Add(emrName, $"The key frames are for {emr.NumParts} bones, but the skeleton has {bones}.");

                // A 12 byte header, then three 12 bit angles for each bone, padded to 4 bytes.
                var expected = 12 + Align((emr.NumParts * 9 + 1) / 2);
                if (emr.KeyFrameSize != expected)
                    Add(emrName, $"A key frame is {emr.KeyFrameSize} bytes, but {emr.NumParts} bones need {expected}.");

                var length = emr.Data.Length - emr.KeyFrameOffset;
                if (length < 0)
                    Add(emrName, "The key frames start outside the section.");
                else
                {
                    keyFrames = length / emr.KeyFrameSize;
                    if (length % emr.KeyFrameSize != 0)
                        Add(emrName, "The last key frame is cut short.", Severity.Warning);
                }
            }

            if (sections[1 + set * 2] is { Length: >= 4 } edd)
                CheckFrames(edd, keyFrames, message => Add($"edd{set}", message));
        }
        return bones;
    }

    private static void CheckFrames(byte[] data, int keyFrames, Action<string> add)
    {
        var table = BinaryPrimitives.ReadUInt16LittleEndian(data.AsSpan(2));
        if (table > data.Length)
        {
            add("The list of animations is not inside the section.");
            return;
        }

        var edd = new Edd1(BioVersion.Biohazard2, data);
        for (var i = 0; i < edd.AnimationCount; i++)
        {
            var animation = edd.Animations[i];
            if (animation.Offset + animation.Count * 4 > data.Length)
            {
                add($"The frames of animation {i} are not inside the section.");
                continue;
            }
            foreach (var frame in edd.GetFrames(i))
            {
                if (frame.Index >= keyFrames)
                {
                    add($"Animation {i} uses key frame {frame.Index}, but there are {keyFrames}.");
                    break;
                }
            }
        }
    }

    /// <summary>
    /// The morph section is: a bit mask of the parts that morph, the offset and length of one
    /// set of bone positions, then for each of those parts the offset and length of its sets of
    /// vertex positions, the number of sets less one, and that many further words.
    /// <see cref="MorphData"/> and <see cref="Morph"/> only read some of these.
    /// </summary>
    private static void CheckMorph(byte[] data, int[]? vertices, int? bones, List<Finding> findings)
    {
        if (data.Length < 12)
            return;

        void Add(string check, int? part, string message, Severity severity = Severity.Error) =>
            findings.Add(new(check, "morph", part, message, severity));
        bool Inside(long offset, long length) => offset >= 0 && length >= 0 && offset + length <= data.Length;

        var mask = (uint)Int(data, 0);
        var skeleton = Int(data, 4);
        var skeletonLength = Int(data, 8);
        if (mask != 0)
        {
            if (bones is int count && skeletonLength != Align(count * 6))
                Add("bone-count", null, $"A set of bone positions is {skeletonLength} bytes, but {count} bones need {Align(count * 6)}.");
            if (!Inside(skeleton, skeletonLength))
                Add("morph-reference", null, "The bone positions are not inside the section.");
        }

        foreach (var (part, offset, length, sets) in MorphRecords(data))
        {
            if (sets < 0)
            {
                Add("morph-reference", part, "The record for this part is not inside the section.");
                return;
            }

            if (vertices != null && part >= vertices.Length)
                Add("morph-reference", part, $"The part is morphed, but the mesh has {vertices.Length} parts.");
            else if (vertices != null && length / 6 > vertices[part])
            {
                // A reskin can hide a part by leaving it one vertex, as the Christmas Yeti does with
                // the licker's tongue. The pack ships like that, so it is not called an error.
                Add("morph-reference", part, $"The morph moves {length / 6} vertices, but the part has {vertices[part]}.",
                    vertices[part] == 1 ? Severity.Warning : Severity.Error);
            }
            if (!Inside(offset, (sets + 1L) * length))
                Add("morph-reference", part, $"The {sets + 1L} sets of positions at {offset} are not inside the section.");
        }
    }

    /// <summary>
    /// The record of each part that morphs, lowest first. <c>Sets</c> is the number of sets less
    /// one, or -1 for a record that is not inside the section, which is the last returned.
    /// </summary>
    internal static IEnumerable<(int Part, int Offset, int Length, int Sets)> MorphRecords(byte[] data)
    {
        bool Inside(long offset, long length) => offset + length <= data.Length;

        var record = 12;
        for (var mask = data.Length >= 12 ? (uint)Int(data, 0) : 0; mask != 0; mask &= mask - 1)
        {
            var part = BitOperations.TrailingZeroCount(mask);
            var sets = Inside(record, 12) ? Int(data, record + 8) : -1;
            if (sets < 0 || !Inside(record + 12, sets * 4L))
            {
                yield return (part, 0, 0, -1);
                yield break;
            }
            yield return (part, Int(data, record), Int(data, record + 4), sets);
            record += 12 + sets * 4;
        }
    }

    private static int Int(byte[] data, int offset) => BinaryPrimitives.ReadInt32LittleEndian(data.AsSpan(offset));

    private static int Align(int length) => (length + Alignment - 1) / Alignment * Alignment;
}
