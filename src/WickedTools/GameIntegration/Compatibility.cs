using WickedTools.Core;
using System.Security.Cryptography;
using System.Text.RegularExpressions;

namespace WickedTools.GameIntegration;

internal static class Compatibility
{
    internal const string Build = "22928553";
    private const string MetadataSha256 = "4C8DFE07E5F5178F8EEFD3D079412EC164EBA5DA798EFD2A2AE03AA37DC79502";

    internal static string? Check(string gameDirectory)
    {
        var game = new DirectoryInfo(gameDirectory);
        var apps = game.Parent?.Parent;
        if (apps == null) return L.SteamMissing;
        var manifest = File.ReadAllText(Path.Combine(apps.FullName, "appmanifest_1371980.acf"));
        string Field(string name) =>
            Regex.Match(manifest, $"(?im)^\\s*\"{name}\"\\s+\"([^\"]*)\"").Groups[1].Value;

        if (Field("appid") != "1371980" || Field("buildid") != Build ||
            !string.Equals(Field("installdir"), game.Name, StringComparison.OrdinalIgnoreCase) ||
            Field("BetaKey") is not ("" or "public"))
            return $"{L.RequiresBuild} {Build}.";

        var path = Path.Combine(gameDirectory, "NoRestForTheWicked_Data", "il2cpp_data",
            "Metadata", "global-metadata.dat");
        using var stream = File.OpenRead(path);
        using var sha = SHA256.Create();
        return Convert.ToHexString(sha.ComputeHash(stream)) == MetadataSha256
            ? null : L.MetadataChanged;
    }
}
