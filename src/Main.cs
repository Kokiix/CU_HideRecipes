using System.Collections.Generic;
using System.IO;
using System.Linq;
using BepInEx;
using CUCoreLib;
using CUCoreLib.Helpers;
using CUCoreLib.Registries;
using HarmonyLib;
using Newtonsoft.Json;
using RecipeHider.Core;

namespace RecipeHider;

[BepInDependency(CUCoreLibPlugin.GUID)]
[BepInPlugin(MyPluginInfo.PLUGIN_GUID, MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
public class RecipeHiderPlugin : BaseUnityPlugin
{
    internal static Dictionary<RecipeIdentifier, Recipes.RecipeCategory> HiddenRecipes = [];

    internal static Recipes.RecipeCategory HiddenCategory;

    private static readonly string FilePath = Path.Combine(Paths.ConfigPath, "hiddenRecipes.json");

    private static readonly Harmony Harmony = new(MyPluginInfo.PLUGIN_GUID);

    private void Awake()
    {
        HiddenCategory = CraftingTabRegistry.Register(
            "hidden",
            AssetLoader.LoadUISprite("CraftmenuIcon.aseprite"),
            "Hidden");

        if (File.Exists(FilePath))
            HiddenRecipes =
                JsonConvert
                    .DeserializeObject<List<KeyValuePair<RecipeIdentifier, Recipes.RecipeCategory>>>(File.ReadAllText(FilePath))
                    .ToDictionary(kvp => kvp.Key, kvp => kvp.Value) ?? [];

        Harmony.PatchAll();
    }

    private void OnDestroy()
    {
        Directory.CreateDirectory(Path.GetDirectoryName(FilePath)!);
        File.WriteAllText(FilePath, JsonConvert.SerializeObject(HiddenRecipes.ToList()));
        Harmony.UnpatchSelf();
    }
}