using System.Numerics;
using IntelOrca.Biohazard.Model;
using NootFit;

namespace NootRender;

/// <summary>A frame of one of an EMD's animations: which of the three sets, animation and frame.</summary>
public readonly record struct Frame(int Set, int Animation, int Time);

public static class Pose
{
    private const int Sets = 3;
    private const float SpeckSize = 0.04f;

    /// <summary>
    /// The middle frame of the first animation that moves the creature. EMD files do not name
    /// their animations, so a walk or move is one whose key frames change their horizontal
    /// speed. One that has the body upside down, such as the G Embryo's roll, is only used if there
    /// is no other. Falls back to animation 0, or null if the model has no animation to show.
    /// </summary>
    public static Frame? Find(EmdFile emd)
    {
        Frame? fallback = null, inverted = null;
        for (var set = 0; set < Sets; set++)
        {
            var edd = (Edd1)emd.GetEdd(set);
            var keyFrames = KeyFramesOf(emd.GetEmr(set));
            for (var animation = 0; animation < edd.AnimationCount; animation++)
            {
                var frames = edd.GetFrames(animation).ToArray();
                if (frames.Length == 0 || frames.Any(x => x.Index >= keyFrames.Length))
                    continue;

                var middle = new Frame(set, animation, frames.Length / 2);
                if (frames.Select(x => keyFrames[x.Index].Speed).Select(x => (x.x, x.z)).Distinct().Count() > 1)
                {
                    if (!IsInverted(emd, keyFrames[frames[middle.Time].Index]))
                        return middle;
                    inverted ??= middle;
                }
                fallback ??= middle;
            }
        }
        return inverted ?? fallback;
    }

    /// <summary>Whether the largest part is upside down, to within 60 degrees.</summary>
    private static bool IsInverted(EmdFile emd, Emr.KeyFrame key)
    {
        var skeleton = SkeletonOf(emd);
        var parts = emd.Md1.ToBuilder().Parts;
        var body = Enumerable.Range(0, skeleton.NumParts).MaxBy(x => LongestSide(parts[x]));
        var parents = new Dictionary<int, int>();
        for (var i = 0; i < skeleton.NumParts; i++)
        {
            foreach (var child in skeleton.GetArmatureParts(i))
                parents[child] = i;
        }
        var up = Vector3.UnitY;
        for (var bone = body; ; bone = parents[bone])
        {
            up = Vector3.TransformNormal(up, RotationOf(key, bone));
            if (!parents.ContainsKey(bone))
                return up.Y < -0.5f;
        }
    }

    // Some armatures only hold key frames, so the bones come from the first one that lists them.
    private static Emr SkeletonOf(EmdFile emd) => Enumerable.Range(0, Sets)
        .Select(emd.GetEmr)
        .FirstOrDefault(x => x.Data.Length >= 8 && x.NumArmatures > 0)
        ?? throw new FitException("The model has no skeleton.");

    private static Matrix4x4 RotationOf(Emr.KeyFrame key, int bone)
    {
        if (bone >= key.NumAngles)
            return Matrix4x4.Identity;
        // The same order as emdui: Z, then Y, then X. 4096 is a full turn.
        var angle = key.GetAngle(bone);
        const float Unit = MathF.Tau / 4096;
        return Matrix4x4.CreateRotationZ(angle.z * Unit) *
            Matrix4x4.CreateRotationY(angle.y * Unit) *
            Matrix4x4.CreateRotationX(angle.x * Unit);
    }

    /// <summary>The mesh with each part placed on its bone, in the given frame or else at rest.</summary>
    public static Shape Apply(EmdFile emd, Frame? frame, IReadOnlyList<Md1.Vector>? offsets = null)
    {
        var skeleton = SkeletonOf(emd);

        Emr.KeyFrame? key = null;
        if (frame is Frame f)
        {
            var index = ((Edd1)emd.GetEdd(f.Set)).GetFrameIndex(f.Animation, f.Time);
            key = KeyFramesOf(emd.GetEmr(f.Set))[index];
        }

        var parts = emd.Md1.ToBuilder().Parts;
        // Unused bones carry a speck (7 units on the Pingu dog), which would upset the framing.
        var longest = parts.Max(LongestSide);
        var faces = new List<Face>();
        var visited = new HashSet<int>();

        void Visit(int bone, Matrix4x4 parent)
        {
            if (!visited.Add(bone))
                return;

            var position = skeleton.GetRelativePosition(bone);
            if (offsets != null && bone < offsets.Count)
                (position.x, position.y, position.z) = (offsets[bone].x, offsets[bone].y, offsets[bone].z);
            var rotation = Matrix4x4.Identity;
            if (key is Emr.KeyFrame k)
            {
                if (bone == 0)
                    position = k.Offset;
                rotation = RotationOf(k, bone);
            }
            var world = rotation * Matrix4x4.CreateTranslation(position.x, position.y, position.z) * parent;

            if (bone < parts.Count && LongestSide(parts[bone]) > longest * SpeckSize)
            {
                Corner Place(Corner c) => c with { Position = Vector3.Transform(c.Position, world) };
                faces.AddRange(Shape.FromPart(parts[bone], Vector3.Zero).Faces
                    .Select(x => x with { A = Place(x.A), B = Place(x.B), C = Place(x.C) }));
            }
            foreach (var child in skeleton.GetArmatureParts(bone))
                Visit(child, world);
        }

        Visit(0, Matrix4x4.Identity);
        return new Shape(faces);
    }

    private static float LongestSide(Md1.Builder.Part part) =>
        part.Positions.Count == 0 ? 0 : Box.Around(part.Positions.Select(Shape.ToVector)).LongestSide;

    private static Emr.KeyFrame[] KeyFramesOf(Emr emr) => emr.Data.Length >= 8 ? emr.KeyFrames : [];
}
