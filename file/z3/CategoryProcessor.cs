using System.Collections.Generic;
using System.Linq;

public class CategoryProcessor
{
    public Dictionary<string, int> CountByCategory(List<CategoryItem> items)
    {
        return items
            .GroupBy(i => i.Category)
            .ToDictionary(g => g.Key, g => g.Count());
    }
}
