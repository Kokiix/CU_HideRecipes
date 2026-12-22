using System.Diagnostics;
using System.Linq;
using RecipeHider.Patches;
using RecipeHider.Serializing;
using UnityEngine;
using UnityEngine.EventSystems;

namespace RecipeHider.Components;

public class RightClickHandler : MonoBehaviour, IPointerClickHandler
{
    internal RecipeIdentifier RecipeId;

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Right)
        {
            var recipe = Recipes.recipes.First(recipe => RecipeId == recipe);
            if (RecipeHiderPlugin.HiddenRecipes.ContainsKey(RecipeId))
            {
                recipe.category = RecipeHiderPlugin.HiddenRecipes[RecipeId];
                RecipeHiderPlugin.HiddenRecipes.Remove(RecipeId);
            }
            else
            {
                RecipeHiderPlugin.HiddenRecipes.Add(RecipeId, recipe.category);
                recipe.category = RecipeHiderPlugin.HiddenCategory;
            }

            PlayerCamera.main.PlayUISound(PlayerCamera.UISoundType.MiniClick);

            if (QolCompatHelper.Enabled) QolCompatHelper.RebuildRecipeList();
            else PlayerCamera.main.RefreshRecipeList();
        }
    }
}