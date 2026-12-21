using System.Collections.Generic;
using JetBrains.Annotations;

namespace RecipeHider.Core;

internal sealed class RecipeItemComparer : IEqualityComparer<RecipeItem>
{
    public static readonly RecipeItemComparer Instance = new();

    public bool Equals(RecipeItem x, RecipeItem y)
    {
        if (ReferenceEquals(x, y)) return true;
        if (x is null || y is null) return false;

        return x.specific == y.specific
               && x.specificId == y.specificId
               && x.isLiquid == y.isLiquid
               && x.quality == y.quality
               && x.minimumCondition.Equals(y.minimumCondition)
               && x.destroyItem == y.destroyItem
               && x.ignoredId == y.ignoredId
               && x.noMaxCondition == y.noMaxCondition;
    }

    public int GetHashCode([CanBeNull] RecipeItem obj)
    {
        if (obj is null) return 0;

        unchecked
        {
            var hash = 17;
            hash = (hash * 397) ^ obj.specific.GetHashCode();
            hash = (hash * 397) ^ (obj.specificId?.GetHashCode() ?? 0);
            hash = (hash * 397) ^ obj.isLiquid.GetHashCode();
            hash = (hash * 397) ^ (obj.quality?.GetHashCode() ?? 0);
            hash = (hash * 397) ^ obj.minimumCondition.GetHashCode();
            hash = (hash * 397) ^ obj.destroyItem.GetHashCode();
            hash = (hash * 397) ^ (obj.ignoredId?.GetHashCode() ?? 0);
            hash = (hash * 397) ^ obj.noMaxCondition.GetHashCode();
            return hash;
        }
    }
}