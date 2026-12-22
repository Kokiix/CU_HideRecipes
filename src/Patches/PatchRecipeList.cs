using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;
using RecipeHider.Components;
using RecipeHider.Serializing;
using UnityEngine;

namespace RecipeHider.Patches;

[HarmonyPatch(typeof(PlayerCamera), nameof(PlayerCamera.RefreshRecipeList))]
public static class AddRightClickHandler
{
    private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
    {
        // Special/RecipeBox is resourceID for recipe gameObj
        var matcher = new CodeMatcher(instructions)
            .MatchForward(useEnd: false, new CodeMatch(ci => ci.OperandIs("Special/RecipeBox")))
            .ThrowIfInvalid("Failed to find Special/RecipeBox");

        // get proper opcodes to reference the Recipe obj
        var recipeListMatcher = matcher.Clone()
            .MatchForward(useEnd: false,
                new CodeMatch(ci => ci.IsLdloc()), // list
                new CodeMatch(ci => ci.IsLdloc()), // num2
                new CodeMatch(ci =>
                    ci.opcode == OpCodes.Callvirt &&
                    ci.operand is MethodInfo { Name: "get_Item" } m &&
                    m.DeclaringType == typeof(List<(Recipe, bool)>)))
            .ThrowIfInvalid("Failed to find list[num2]");
        var loadList = new CodeInstruction(
            recipeListMatcher.Opcode,
            recipeListMatcher.Operand);
        var loadNum2 = new CodeInstruction(
            recipeListMatcher.InstructionAt(1).opcode,
            recipeListMatcher.InstructionAt(1).operand);

        // for each recipe gameobj, insert Recipe obj id into rclickhandler
        return matcher
            .MatchForward(useEnd: false, new CodeMatch(ci =>
                ci.opcode == OpCodes.Call &&
                ci.operand is MethodInfo { Name: "Create" } m &&
                m.ReturnType == typeof(GameObject)))
            .ThrowIfInvalid("Failed to find Utils.Create")
            .Advance(1)
            .Insert(
                new CodeInstruction(OpCodes.Dup),
                loadList,
                loadNum2,
                Transpilers.EmitDelegate(static (GameObject go, List<(Recipe, bool)> recipeList, int num2) =>
                {
                    var recipe = recipeList[num2].Item1;
                    go.AddComponent<RightClickHandler>().RecipeId = new RecipeIdentifier(recipe.result.id, recipe.items);
                })
            )
            .InstructionEnumeration();
    }
}

[HarmonyPatch]
public static class AddRightClickHandlerQol
{
    private static bool Prepare()
    {
        return QolCompatHelper.Enabled;
    }

    private static MethodBase TargetMethod()
    {
        return QolCompatHelper.SetUpRecipeRowMethodBase();
    }

    private static void Postfix(GameObject recipeBox, Recipe recipe)
    {
        var id = new RecipeIdentifier(recipe.result.id, recipe.items);
        if (!recipeBox.TryGetComponent(out RightClickHandler r))
            r = recipeBox.AddComponent<RightClickHandler>();
        r.RecipeId = id;
    }
}

[HarmonyPatch(typeof(Recipes), nameof(Recipes.GetVisibleRecipes))]
public static class FilterHiddenRecipesFromNonHiddenCategories
{
    private static void Postfix(ref List<Recipe> __result)
    {
        if (PlayerCamera.main.selectedRecipeCategory != RecipeHiderPlugin.HiddenCategory && __result != null)
            __result.RemoveAll(recipe => recipe != null &&
                                         RecipeHiderPlugin.HiddenRecipes.ContainsKey(new RecipeIdentifier(recipe.result.id,
                                             recipe.items)));
    }
}