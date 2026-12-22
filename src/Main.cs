using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using BepInEx;
using CUCoreLib;
using CUCoreLib.Helpers;
using CUCoreLib.Registries;
using HarmonyLib;
using Newtonsoft.Json;
using RecipeHider.Serializing;
using UnityEngine;
using UpdateChecker = QoL_Unknown.UpdateChecker;

namespace RecipeHider;

[BepInDependency(UpdateChecker.PluginGuid, BepInDependency.DependencyFlags.SoftDependency)]
[BepInDependency(CUCoreLibPlugin.GUID)]
[BepInPlugin(MyPluginInfo.PLUGIN_GUID, MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
public class RecipeHiderPlugin : BaseUnityPlugin
{
    internal static Dictionary<RecipeIdentifier, Recipes.RecipeCategory> HiddenRecipes = [];

    internal static Recipes.RecipeCategory HiddenCategory;

    private static readonly string FilePath = Path.Combine(Paths.ConfigPath, "hiddenRecipes.json");

    private static readonly Harmony Harmony = new(MyPluginInfo.PLUGIN_GUID);

    private static readonly JsonSerializerSettings JsonSettings = new();


    private bool _kokiDebug;

    private void Awake()
    {
        HiddenCategory = CraftingTabRegistry.Register(
            "hidden",
            AssetLoader.LoadUISprite("CraftmenuIcon.aseprite"),
            "Hidden");

        JsonSettings.Converters.Add(new QualityJsonConverter());
        if (File.Exists(FilePath))
            HiddenRecipes =
                JsonConvert
                    .DeserializeObject<List<KeyValuePair<RecipeIdentifier, Recipes.RecipeCategory>>>(File.ReadAllText(FilePath),
                        JsonSettings)
                    .ToDictionary(kvp => kvp.Key, kvp => kvp.Value) ?? [];

        Harmony.PatchAll();

        if (Environment.CommandLine.Contains("--koki-debug"))
            _kokiDebug = true;
    }

    private void Update()
    {
        if (!_kokiDebug) return;
        if (Input.GetKeyDown(KeyCode.Alpha4))
        {
        }
        else if (Input.GetKeyDown(KeyCode.Alpha5))
        {
        }
        else if (Input.GetKeyDown(KeyCode.Alpha6))
        {
        }
    }

    private void OnDestroy()
    {
        Directory.CreateDirectory(Path.GetDirectoryName(FilePath)!);
        File.WriteAllText(FilePath, JsonConvert.SerializeObject(HiddenRecipes.ToList(), JsonSettings));
        Harmony.UnpatchSelf();
    }
}
