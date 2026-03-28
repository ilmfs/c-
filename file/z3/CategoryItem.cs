public class CategoryItem
{
    public string Category { get; set; }
    public string Name { get; set; }
    public CategoryItem(string category, string name)
    {
        Category = category;
        Name = name;
    }
}
