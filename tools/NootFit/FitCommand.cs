using System.Globalization;
using System.Text.Json;
using IntelOrca.Biohazard.Model;
using NootInventory;

namespace NootFit;

public static class FitCommand
{
    private const string Usage =
        "Usage: NootFit --pingu <EM020.EMD> --pingu-tim <EM020.TIM> --target <EM0xx.EMD> --out <directory> --id <hex> [--quads on|off] [--budget off|on|<bytes>]\n" +
        "       NootFit --audit <EMD> --tim <TIM> [--page <number>]";

    public static int Run(string[] args)
    {
        string[] names = ["--pingu", "--pingu-tim", "--target", "--out", "--id"];
        var options = new Dictionary<string, string>();
        for (var i = 0; i + 1 < args.Length; i += 2)
            options[args[i]] = args[i + 1];
        if (options.ContainsKey("--audit"))
            return RunAudit(args, options);
        var quads = options.GetValueOrDefault("--quads", "on");
        var budget = options.GetValueOrDefault("--budget", "off");
        var count = names.Length + (options.ContainsKey("--quads") ? 1 : 0) + (options.ContainsKey("--budget") ? 1 : 0);
        var bytes = 0;
        if (args.Length != count * 2 || quads is not ("on" or "off") ||
            budget is not ("on" or "off") && !int.TryParse(budget, NumberStyles.None, CultureInfo.InvariantCulture, out bytes) ||
            !names.All(options.ContainsKey) || !TryParseId(options["--id"], out var id))
        {
            Console.Error.WriteLine(Usage);
            return 1;
        }

        try
        {
            Run(options["--pingu"], options["--pingu-tim"], options["--target"], options["--out"], id, quads == "on",
                budget != "off", budget is "on" or "off" ? null : bytes);
            return 0;
        }
        catch (Exception ex) when (ex is FitException or IOException or UnauthorizedAccessException)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            return 1;
        }
    }

    private static int RunAudit(string[] args, Dictionary<string, string> options)
    {
        int? page = null;
        if (options.TryGetValue("--page", out var text))
            page = int.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out var number) ? number : -1;
        if (!options.ContainsKey("--tim") || page is < 0 or > 15 || args.Length != (page == null ? 4 : 6))
        {
            Console.Error.WriteLine(Usage);
            return 1;
        }

        try
        {
            var tim = new TimImage(File.ReadAllBytes(options["--tim"]), options["--tim"]);
            Console.WriteLine($"TIM: {tim.Width} x {tim.Height}, {tim.BitsPerPixel} bits per pixel, {tim.Palettes} palettes");
            // The PC game's models have a palette for each page.
            foreach (var part in TextureAudit.Read(Fitter.ReadEmd(options["--audit"]).Md1, tim, page, page))
            {
                Console.WriteLine(
                    $"part {part.Part,2}: U {part.MinU}-{part.MaxU}, V {part.MinV}-{part.MaxV}, " +
                    $"page {string.Join("+", part.Pages)}, palette {string.Join("+", part.Palettes)}, " +
                    $"average {part.Total?.Average.ToString() ?? "none"}" +
                    string.Concat(part.Regions.Select(x => $", {x.Key.Name} {x.Value.Average}")) +
                    (part.Outside == 0 ? "" : $", {part.Outside} texels outside the TIM"));
            }
            return 0;
        }
        catch (Exception ex) when (ex is FitException or IOException or UnauthorizedAccessException)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            return 1;
        }
    }

    private static bool TryParseId(string text, out byte id) => byte.TryParse(
        text.StartsWith("0x", StringComparison.OrdinalIgnoreCase) ? text[2..] : text,
        NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture, out id);

    private static void Run(string pinguPath, string pinguTimPath, string targetPath, string outDir, byte id, bool quads, bool budgeted, int? budget)
    {
        var emdPath = Path.GetFullPath(Path.Combine(outDir, $"EM0{id:X2}.EMD"));
        var timPath = Path.ChangeExtension(emdPath, ".TIM");
        foreach (var input in new[] { pinguPath, pinguTimPath, targetPath })
        {
            if (Path.GetFullPath(input).Equals(emdPath, StringComparison.OrdinalIgnoreCase) ||
                Path.GetFullPath(input).Equals(timPath, StringComparison.OrdinalIgnoreCase))
                throw new FitException($"--out would overwrite {input}. Choose another directory.");
        }

        var pingu = PinguModel.Read(pinguPath);
        var emd = Fitter.ReadEmd(targetPath);
        var (size, inventoryTim) = ReadInventory(id);
        // A few creatures are not in the inventory, so are measured here.
        size ??= EnemyModel.Read(targetPath, targetPath).BoundingSize
            ?? throw new FitException($"{targetPath} has no mesh to measure.");
        var limits = ReadLimits(targetPath, inventoryTim);
        byte[] tim;
        if (budgeted)
        {
            var skin = $"{Path.GetFileName(Path.GetDirectoryName(emdPath))}/{Path.GetFileName(emdPath)}";
            (emd, tim) = MeshBudget.Fit(
                pingu, pinguTimPath, targetPath, limits, size, id, quads, budget ?? emd.Md1.Data.Length, skin);
        }
        else
        {
            Fitter.Fit(pingu, emd, size, id, quads);
            tim = Texture.Convert(File.ReadAllBytes(pinguTimPath), pinguTimPath, limits, emd.Md1);
        }

        // Only write once both files are known to be good.
        Directory.CreateDirectory(outDir);
        emd.Save(emdPath);
        File.WriteAllBytes(timPath, tim);
        var parts = emd.Md1.ToBuilder().Parts;
        Console.WriteLine(
            $"Wrote {emdPath} ({parts.Count} parts, {parts.Sum(x => x.Positions.Count)} vertices, " +
            $"{parts.Sum(x => x.Triangles.Count + x.Quads.Count)} polygons) and its TIM.");
    }

    /// <summary>The target's limits come from the TIM next to it, or else from the inventory.</summary>
    private static TextureLimits ReadLimits(string targetPath, TimInfo? inventoryTim)
    {
        var name = Path.GetFileNameWithoutExtension(targetPath) + ".tim";
        var path = Directory.EnumerateFiles(Path.GetDirectoryName(Path.GetFullPath(targetPath))!)
            .FirstOrDefault(x => Path.GetFileName(x).Equals(name, StringComparison.OrdinalIgnoreCase));
        if (path != null)
            return TextureLimits.Of(File.ReadAllBytes(path), path);
        if (inventoryTim != null)
            return new TextureLimits(inventoryTim.Width, inventoryTim.Height, inventoryTim.Width / TextureLimits.PageWidth);
        throw new FitException($"There is no {name} next to the target, so its texture limits are not known.");
    }

    private static (BoundingSize?, TimInfo?) ReadInventory(byte id)
    {
        var path = new[] { Directory.GetCurrentDirectory(), AppContext.BaseDirectory }
            .SelectMany(start => Ancestors(new DirectoryInfo(start)))
            .Select(x => Path.Combine(x.FullName, "docs", "noot", Report.JsonFileName))
            .FirstOrDefault(File.Exists)
            ?? throw new FitException($"docs/noot/{Report.JsonFileName} was not found. Run this from inside the repository.");

        using var json = JsonDocument.Parse(File.ReadAllText(path));
        var enemy = json.RootElement.GetProperty("enemies").EnumerateArray()
            .FirstOrDefault(x => x.GetProperty("id").GetString() == $"0x{id:X2}");
        if (enemy.ValueKind != JsonValueKind.Object ||
            !enemy.TryGetProperty("model", out var model) || model.ValueKind != JsonValueKind.Object)
            return default;

        var options = new JsonSerializerOptions(JsonSerializerDefaults.Web);
        return (
            model.GetProperty("boundingSize").Deserialize<BoundingSize>(options),
            model.GetProperty("tim").Deserialize<TimInfo>(options));
    }

    private static IEnumerable<DirectoryInfo> Ancestors(DirectoryInfo? directory)
    {
        for (; directory != null; directory = directory.Parent)
            yield return directory;
    }
}
