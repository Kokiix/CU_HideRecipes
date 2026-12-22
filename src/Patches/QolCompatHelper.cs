using System.Reflection;
using System.Runtime.CompilerServices;
using BepInEx.Bootstrap;
using HarmonyLib;
using QoL_Unknown;

namespace RecipeHider.Patches;

public static class QolCompatHelper
{
    private static bool? _enabled;
    public static bool Enabled => _enabled ??= Chainloader.PluginInfos.ContainsKey(UpdateChecker.PluginGuid);

    [MethodImpl(MethodImplOptions.NoInlining)]
    internal static MethodBase SetUpRecipeRowMethodBase()
    {
        return AccessTools.Method(typeof(CraftingModule), nameof(CraftingModule.SetUpRecipeRow));
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    internal static void RebuildRecipeList()
    {
        CraftingModule.RebuildRecipeList(PlayerCamera.main);
    }
}