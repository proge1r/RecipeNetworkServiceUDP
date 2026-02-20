namespace RecipeServer.Models
{
    public class RecipeResponse
    {
        public string? RecipeTitle { get; set; }
        public string? Content { get; set; }
        public byte[]? ImageBytes { get; set; }
    }
}