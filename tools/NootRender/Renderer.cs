using System.Numerics;
using IntelOrca.Biohazard;
using NootFit;

namespace NootRender;

public enum View { Side, Front }

/// <summary>ARGB pixels, where 0 is background.</summary>
public sealed record Image(int Width, int Height, uint[] Pixels);

public sealed class Texture
{
    // Palettes are stored in video memory from row 480, and a CLUT ID holds the row from bit 6.
    private const int FirstClut = 480 << 6;

    private readonly TimFile _tim;
    private readonly int _palettes;

    public Texture(string path)
    {
        var data = File.ReadAllBytes(path);
        _palettes = TextureLimits.Of(data, path).Palettes;
        _tim = new TimFile(data);
    }

    public uint Sample(Vector2 uv, ushort page, ushort clut)
    {
        var x = Math.Clamp((page & 0x0F) * TextureLimits.PageWidth + (int)uv.X, 0, _tim.Width - 1);
        var y = Math.Clamp((int)uv.Y, 0, _tim.Height - 1);
        return _tim.GetPixel(x, y, Math.Clamp((clut - FirstClut) >> 6, 0, _palettes - 1));
    }
}

/// <summary>An unlit, orthographic software rasteriser.</summary>
public static class Renderer
{
    public const int Size = 512;
    private const int Margin = 8;

    public static Image Render(Shape shape, Texture texture, View view)
    {
        if (shape.Faces.Count == 0)
            throw new FitException("The model has no mesh to render.");

        // As in the game, +X is forward and +Y is down. Returns screen X, screen Y and depth.
        Vector3 Project(Vector3 p) => view == View.Side ? p : new Vector3(p.Z, p.Y, -p.X);

        var box = Box.Around(shape.Faces.SelectMany(x => x.Corners).Select(x => Project(x.Position)));
        var scale = (Size - 2 * Margin) / MathF.Max(MathF.Max(box.Size.X, box.Size.Y), 1);
        var offset = new Vector3(Size / 2f, Size / 2f, 0) - new Vector3(box.Centre.X, box.Centre.Y, 0) * scale;

        var pixels = new uint[Size * Size];
        var depth = new float[Size * Size];
        Array.Fill(depth, float.MaxValue);
        foreach (var face in shape.Faces)
        {
            var a = Project(face.A.Position) * scale + offset;
            var b = Project(face.B.Position) * scale + offset;
            var c = Project(face.C.Position) * scale + offset;
            var area = Edge(a, b, c.X, c.Y);
            if (MathF.Abs(area) < 1e-6f)
                continue;

            var min = Vector3.Max(Vector3.Min(a, Vector3.Min(b, c)), Vector3.Zero);
            var max = Vector3.Min(Vector3.Max(a, Vector3.Max(b, c)), new Vector3(Size - 1));
            for (var y = (int)min.Y; y <= (int)max.Y; y++)
            {
                for (var x = (int)min.X; x <= (int)max.X; x++)
                {
                    var wa = Edge(b, c, x + 0.5f, y + 0.5f) / area;
                    var wb = Edge(c, a, x + 0.5f, y + 0.5f) / area;
                    var wc = 1 - wa - wb;
                    if (wa < -1e-4f || wb < -1e-4f || wc < -1e-4f)
                        continue;

                    var z = wa * a.Z + wb * b.Z + wc * c.Z;
                    var i = y * Size + x;
                    if (z >= depth[i])
                        continue;

                    var colour = texture.Sample(face.A.Uv * wa + face.B.Uv * wb + face.C.Uv * wc, face.Page, face.Clut);
                    if (colour == 0)
                        continue;
                    pixels[i] = colour;
                    depth[i] = z;
                }
            }
        }
        return new Image(Size, Size, pixels);
    }

    private static float Edge(Vector3 a, Vector3 b, float x, float y) =>
        (b.X - a.X) * (y - a.Y) - (b.Y - a.Y) * (x - a.X);
}
