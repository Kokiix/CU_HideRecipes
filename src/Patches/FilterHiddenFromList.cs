using System.Collections.Generic;
using HarmonyLib;
using RecipeHider.Serializing;

namespace RecipeHider.Patches;

[HarmonyPatch(typeof(Recipes), nameof(Recipes.GetVisibleRecipes))]
public static class FilterHiddenRecipesFromNonHiddenCategories
{
    private static void Postfix(ref List<Recipe> __result)
    {
        if (__result == null) return;

        var hiddenCatSelected = PlayerCamera.main != null &&
                                PlayerCamera.main.selectedRecipeCategory == RecipeHiderPlugin.HiddenCategory;

        __result.RemoveAll(recipe =>
        {
            if (recipe == null) return false;

            if (!RecipeHiderPlugin.HiddenRecipes.ContainsKey(new RecipeIdentifier(recipe.result.id, recipe.items)))
                return false;

            if (hiddenCatSelected)
                recipe.category = RecipeHiderPlugin.HiddenCategory;

            return !hiddenCatSelected;
        });
    }
}