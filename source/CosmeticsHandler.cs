using System.IO;
using System.Linq;
using System.Reflection;
using BepInEx;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;

namespace TownOfUs;

public static class CosmeticsHandler
{
    private static MethodInfo queueBundleDownloadHandler;
    public static void InitCorsac()
    {
        if (!IL2CPPChainloader.Instance.Plugins.TryGetValue("CorsacCosmetics", out var value))
        {
            Error("No custom cosmetics loaded because Corsac Cosmetics was not found.");
            return;
        }

        var corsacPlugin = (value.Instance as BasePlugin)!;
        var corsacAssembly = corsacPlugin.GetType().Assembly;
        var corsacTypes = AccessTools.GetTypesFromAssembly(corsacAssembly);
        var floorHandler = corsacTypes.First(t => t.Name == "PluginCompat");
        queueBundleDownloadHandler = AccessTools.Method(floorHandler, "QueueBundleDownload", [typeof(string), typeof(string)]);
        Message("Corsac Cosmetics was detected");
        if (TownOfUs.AutoDownloadCosmetics.Value)
        {
            Info("Attempting to add ToU Cosmetics.");
            Directory.CreateDirectory(BundlePath);

            foreach (var cosmetic in CosmeticsArray)
            {
                TryDownloadCosmeticBundle(Path.Combine(BundlePath, $"TownOfUs.{cosmetic}.ccb"),
                    $"https://github.com/AU-Avengers/TownOfUs-Cosmetics/raw/refs/heads/main/Bundles/TownOfUs.{cosmetic}.ccb");
            }
        }
        else
        {
            Info("No custom cosmetics loaded.");
        }
    }
    public static string BasePath { get; } = Path.Combine(
        TownOfUs.IsMobile ? TownOfUs.StarlightPath : Paths.GameRootPath,
        "CorsacCosmetics"
    );

    public static string BundlePath { get; } = Path.Combine(BasePath, "Bundles");

    public static readonly string[] CosmeticsArray =
    [
        "15Streamers",
        "Atony",
        "GhostEjims",
        "HannahTheBeef",
        "Kazumai",
        "LittleDooDoo",
        "OneOffs",
        "Ophidian",
        "PhasmoFireGod",
        "Pigoletto",
        "Ressnie",
        "Rum",
        "Sarinjin",
        "SugaNope",
        "Sweetrolled",
        "TheLastShaymin",
        "Tori"
    ];
    public static void TryDownloadCosmeticBundle(string bundlePath, string downloadLink, string? outputFolder = null)
    {
        if (File.Exists(bundlePath))
        {
            return;
        }

        queueBundleDownloadHandler.Invoke(null, [downloadLink, outputFolder]);
    }
}