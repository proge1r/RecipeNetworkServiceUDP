public class Recipe
{
    public string Name { get; set; } = string.Empty;
    public List<string> Ingredients { get; set; } = new();
    public string Instructions { get; set; } = string.Empty;
    public string ImagePath { get; set; } = string.Empty;
}