using System.Numerics;

namespace NootFit;

/// <summary>A rectangle of a texture page, including its edges.</summary>
public sealed record TextureRegion(string Name, int Left, int Top, int Right, int Bottom)
{
    public bool Contains(int u, int v) => u >= Left && u <= Right && v >= Top && v <= Bottom;
}

/// <summary>What is where in the Pingu EM020.TIM. All of it is on page 0, drawn with palette 0.</summary>
public static class PinguTexture
{
    /// <summary>The black of the head, back and wings. The eyes are drawn on top of it.</summary>
    public static readonly TextureRegion Body = new("body", 0, 0, 127, 170);
    public static readonly TextureRegion Belly = new("belly", 0, 171, 127, 218);
    public static readonly TextureRegion BeakAndFeet = new("beak/feet", 0, 219, 127, 255);
    /// <summary>The eyes are white rings, so these also hold a black pupil and corners.</summary>
    public static readonly TextureRegion LeftEye = new("left eye", 28, 23, 48, 43);
    public static readonly TextureRegion RightEye = new("right eye", 75, 23, 96, 44);

    public static readonly Rgb Black = new(8, 0, 0);
    public static readonly Rgb White = new(255, 255, 255);
    public static readonly Rgb Orange = new(255, 99, 0);

    // The eyes come first as they lie inside the body.
    private static readonly TextureRegion[] s_regions = [LeftEye, RightEye, Body, Belly, BeakAndFeet];

    /// <summary>Whether the bounds of a face's corners on page 0 touch an eye.</summary>
    public static bool ShowsEye(IEnumerable<Vector2> corners)
    {
        var (min, max) = (corners.Aggregate(Vector2.Min), corners.Aggregate(Vector2.Max));
        return new[] { LeftEye, RightEye }.Any(x =>
            max.X >= x.Left && min.X <= x.Right && max.Y >= x.Top && min.Y <= x.Bottom);
    }

    /// <summary>The region that a point on page 0 is in, or null if it is off the page.</summary>
    public static TextureRegion? RegionAt(int u, int v) => s_regions.FirstOrDefault(x => x.Contains(u, v));
}
