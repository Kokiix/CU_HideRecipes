using BepInEx;
using CUCoreLib;
using CUCoreLib.Helpers;
using CUCoreLib.Registries;
using HarmonyLib;

namespace RecipeHider;

[BepInDependency(CUCoreLibPlugin.GUID)]
[BepInPlugin(MyPluginInfo.PLUGIN_GUID, MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
public class RecipeHiderPlugin : BaseUnityPlugin
{
    private static readonly Harmony Harmony = new(MyPluginInfo.PLUGIN_GUID);

    private void Awake()
    {
        Harmony.PatchAll();

        CraftingTabRegistry.Register(
            "hidden",
            AssetLoader.LoadUISprite("CraftmenuIcon.aseprite"),
            "Hidden");
    }

    private void OnDestroy()
    {
        Harmony.UnpatchSelf();
    }
}