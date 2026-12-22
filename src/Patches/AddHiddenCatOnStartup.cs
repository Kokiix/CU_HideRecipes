using System.Linq;
using HarmonyLib;
using RecipeHider.Serializing;

namespace RecipeHider.Patches;

// can't be on Recipes.SetUpRecipes because it has to include modded items
[HarmonyPatch(typeof(Body), nameof(Body.Awake))]
public class AddHiddenCatOnStartup
{
    private static bool _hasAppliedPatch;

    private static void Postfix()
    {
        if (!_hasAppliedPatch)
        {
            Recipes.recipes
                .Where(recipe =>
                    RecipeHiderPlugin.HiddenRecipes.ContainsKey(new RecipeIdentifier(recipe.result.id, recipe.items)))
                .Do(recipe => recipe.category = RecipeHiderPlugin.HiddenCategory);
            _hasAppliedPatch = true;
        }
    }
}