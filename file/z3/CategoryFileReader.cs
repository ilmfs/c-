using System;
using System.Collections.Generic;
using System.IO;
public class CategoryFileReader
{
    private readonly string _filePath = "file.data";
    public List<CategoryItem> ReadItems()
    {
        var items = new List<CategoryItem>();
        if (!File.Exists(_filePath))
            return items;
        foreach (var line in File.ReadAllLines(_filePath))
        {
            if (string.IsNullOrWhiteSpace(line))
                continue;
            var parts = line.Split(';');
            if (parts.Length == 2)
            {
                items.Add(new CategoryItem(parts[0], parts[1]));
            }
        }
        return items;
    }
}
