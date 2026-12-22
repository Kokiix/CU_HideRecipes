using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;

namespace RecipeHider.Serializing;

[method: JsonConstructor]
internal readonly record struct RecipeIdentifier(string OutputId, List<RecipeItem> Ingredients)
{
    public readonly List<RecipeItem> Ingredients = Ingredients;
    public readonly string OutputId = OutputId;

    public bool Equals(RecipeIdentifier other)
    {
        if (OutputId != other.OutputId) return false;

        if (Ingredients is null || other.Ingredients is null)
            return Ingredients is null && other.Ingredients is null;

        return Ingredients.SequenceEqual(other.Ingredients, RecipeItemComparer.Instance);
    }

    public static implicit operator RecipeIdentifier(Recipe recipe)
    {
        if (recipe is null) return default;
        return new RecipeIdentifier(recipe.result.id, recipe.items);
    }

    public override int GetHashCode()
    {
        unchecked
        {
            var hash = OutputId?.GetHashCode() ?? 0;
            if (Ingredients != null)
                foreach (var item in Ingredients)
                    hash = (hash * 397) ^ RecipeItemComparer.Instance.GetHashCode(item);

            return hash;
        }
    }
}