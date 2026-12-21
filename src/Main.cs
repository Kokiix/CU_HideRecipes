using BepInEx;
using CUCoreLib;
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
    }

    private void OnDestroy()
    {
        Harmony.UnpatchSelf();
    }
}