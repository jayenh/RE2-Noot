using NootFit;

namespace NootRender;

/// <summary>
/// Renders the repainted [NOOT] Pingu Birkin skins at rest, next to the same mesh with the
/// Christmas TIM. See docs/noot/birkin-repaint-renders.md.
/// </summary>
public static class BirkinRepaint
{
    public const string ImageDirectory = "docs/noot/images/birkin-repaint";

    // (skin number, EMD name, Christmas TIM), as in tools/noot/repaint_birkin.py.
    private static readonly (int Number, string Name, string XmasTim)[] Skins =
    [
        (1, "EM030", "[XMAS] Mutant Santa 1/em030.TIM"),
        (2, "EM031", "[XMAS] Mutant Santa 2/em031.TIM"),
        (4, "EM033", "[XMAS] Mutant Santa 3/EM033.TIM"),
        (5, "EM034", "[XMAS] Mutant Santa 4/em034.TIM"),
    ];

    public static void Run(string repository, string outDir)
    {
        var noot = Path.Combine(repository, "Noot Files/DATAPACKS/NootEdition/data/re2/emd");
        var xmas = Path.Combine(repository, "Christmas Files/DATAPACKS/XmasEdition/data/re2/emd");
        Directory.CreateDirectory(outDir);
        foreach (var (number, name, xmasTim) in Skins)
        {
            var skin = Path.Combine(noot, $"[NOOT] Pingu Birkin {number}", name);
            var emd = Fitter.ReadEmd(skin + ".EMD");
            var shape = Pose.Apply(emd, null);
            var pingu = new Texture(skin + ".TIM");
            void Save(Texture texture, View view, string suffix) =>
                Png.Save(Renderer.Render(shape, texture, view), Path.Combine(outDir, $"birkin{number}-{suffix}.png"));

            Save(pingu, View.Front, "pingu-front");
            Save(pingu, View.Side, "pingu-side");
            Save(new Texture(Path.Combine(xmas, xmasTim)), View.Front, "xmas-front");
        }
    }
}
