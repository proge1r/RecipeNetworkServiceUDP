namespace RecipeClient.Models
{
    public class RecipeResponse
    {
        public string Content { get; set; } = string.Empty;

        public byte[]? ImageBytes { get; set; }

        public string? RecipeTitle { get; set; }
    }
}