using System.Numerics;
using IntelOrca.Biohazard;
using IntelOrca.Biohazard.Model;
using NootFit;

namespace NootBoss;

/// <summary>
/// Fits Pingu to a creature whose morph data leaves too little room in a mesh part for the
/// whole of Pingu (the G form 0x36), by giving Pingu less detail. Takes NootFit's arguments.
/// </summary>
public static class MorphFit
{
    public static int Run(string[] args)
    {
        var options = new Dictionary<string, string>();
        for (var i = 0; i + 1 < args.Length; i += 2)
            options[args[i]] = args[i + 1];
        if (!options.TryGetValue("--target", out var targetPath) ||
            !options.TryGetValue("--out", out var outDir) ||
            !options.TryGetValue("--id", out var id))
        {
            Console.Error.WriteLine("Usage: NootBoss, with the same arguments as NootFit.");
            return 1;
        }

        var temp = Directory.CreateTempSubdirectory("nootboss").FullName;
        try
        {
            var target = Fitter.ReadEmd(targetPath);
            var oldParts = target.Md1.ToBuilder().Parts;
            var bones = target.GetEmr(0).NumParts;
            // The size in bytes of the first set of morph positions, as in NootFit.
            var morphCount = BitConverter.ToInt32(target.GetMorph(0).Data.Span[16..]) / 6;
            var morphSpare = Enumerable.Range(bones, oldParts.Count - bones)
                .First(i => oldParts[i].Positions.Count >= morphCount);

            // NootFit only uses the old mesh for its bounds and vertex counts, so cut it down to
            // make room: the body to its bounds, and the morphing spare to a speck.
            var stubbed = target.Md1.ToBuilder();
            var box = Box.Around(oldParts[0].Positions.Select(Shape.ToVector));
            stubbed.Parts[0] = Stub(box.Min, box.Max);
            stubbed.Parts[morphSpare] = Stub(box.Centre);
            target.Md1 = stubbed.ToMesh();

            // NootFit will not write over its input, and names its output after the ID.
            var input = Directory.CreateDirectory(Path.Combine(temp, "in")).FullName;
            var output = Path.Combine(temp, "out");
            var stubPath = Path.Combine(input, Path.GetFileName(targetPath));
            target.Save(stubPath);
            var timName = Path.GetFileNameWithoutExtension(targetPath) + ".tim";
            var tim = Directory.EnumerateFiles(Path.GetDirectoryName(Path.GetFullPath(targetPath))!)
                .First(x => Path.GetFileName(x).Equals(timName, StringComparison.OrdinalIgnoreCase));
            File.Copy(tim, Path.Combine(input, Path.GetFileName(tim)));

            options["--target"] = stubPath;
            options["--out"] = output;
            var result = FitCommand.Run(options.SelectMany(x => new[] { x.Key, x.Value }).ToArray());
            if (result != 0)
                return result;

            var fitted = Directory.GetFiles(output, "*.EMD").Single();
            var emd = Fitter.ReadEmd(fitted);
            var mesh = emd.Md1.ToBuilder();
            // NootFit kept the two stub vertices free at the start of the body.
            var body = Shape.FromPart(mesh.Parts[0], Vector3.Zero);
            mesh.Parts[0] = Reduce(body, oldParts[0].Positions.Count);
            mesh.Parts[morphSpare] = Reduce(body, Math.Max(oldParts[morphSpare].Positions.Count, morphCount));
            Fitter.CheckLimits(mesh);
            emd.Md1 = mesh.ToMesh();

            Directory.CreateDirectory(outDir);
            var emdPath = Path.Combine(outDir, Path.GetFileName(fitted));
            emd.Save(emdPath);
            File.Copy(Path.ChangeExtension(fitted, ".TIM"), Path.ChangeExtension(emdPath, ".TIM"), true);
            Console.WriteLine($"Reduced the detail of 0x{id} and wrote {emdPath}.");
            return 0;
        }
        catch (Exception ex) when (ex is FitException or IOException or UnauthorizedAccessException)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            return 1;
        }
        finally
        {
            Directory.Delete(temp, true);
        }
    }

    private static Md1.Builder.Part Stub(params Vector3[] points)
    {
        var part = new Md1.Builder.Part();
        part.Positions.AddRange(points.Select(x => new Md1.Vector((short)x.X, (short)x.Y, (short)x.Z)));
        return part;
    }

    /// <summary>
    /// A part with <paramref name="reserved"/> unused vertices followed by the shape, with its
    /// vertices merged until the part is within NootFit's limit.
    /// </summary>
    private static Md1.Builder.Part Reduce(Shape shape, int reserved)
    {
        for (var cell = 1f; cell < short.MaxValue; cell *= 1.05f)
        {
            var merged = new Dictionary<Vector3, Vector3>();
            Corner Snap(Corner corner)
            {
                var p = corner.Position / cell;
                var key = new Vector3(MathF.Floor(p.X), MathF.Floor(p.Y), MathF.Floor(p.Z));
                merged.TryAdd(key, corner.Position);
                return corner with { Position = merged[key] };
            }
            var faces = shape.Faces
                .Select(x => x with { A = Snap(x.A), B = Snap(x.B), C = Snap(x.C) })
                .ToArray();
            var part = new Shape(faces).ToPart(reserved);
            if (part.Positions.Count <= Fitter.MaxPartVertices)
                return part;
        }
        throw new FitException($"There is no room for Pingu after {reserved} reserved vertices.");
    }
}
