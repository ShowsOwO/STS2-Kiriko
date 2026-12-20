using Godot;

using System.Text.RegularExpressions;

namespace KirikoMod.KirikoModCode.Extensions;

//Mostly utilities to get asset paths.
public static class StringExtensions
{
    public static string ToAssetStem(this Type type) =>
        Regex.Replace(type.Name, "(?<!^)([A-Z])", "_$1").ToLowerInvariant();

    public static string ImagePath(this string path) => $"{MainFile.ResPath}/images/{path}";

    private static string ResolveIcon(string folder, string name)
    {
        string path = $"{folder}/{name}".ImagePath();
        if (ResourceLoader.Exists(path)) return path;
        string vector = Path.ChangeExtension(path, ".svg");
        return ResourceLoader.Exists(vector) ? vector : Path.ChangeExtension(path, ".webp");
    }

    public static string CardImagePath(this string path) => ResolveIcon("card_portraits", path);
    public static string PowerImagePath(this string path) => ResolveIcon("powers", path);
    public static string BigPowerImagePath(this string path) =>
        ResourceLoader.Exists(ResolveIcon("powers/big", path)) ? ResolveIcon("powers/big", path) : path.PowerImagePath();
    public static string RelicImagePath(this string path) => ResolveIcon("relics", path);
    public static string BigRelicImagePath(this string path) =>
        ResourceLoader.Exists($"relics/big/{path}".ImagePath()) ? $"relics/big/{path}".ImagePath() : path.RelicImagePath();
    public static string PotionImagePath(this string path) => ResolveIcon("potions", path);
    public static string CharacterUiPath(this string path) => $"charui/{path}".ImagePath();
}
