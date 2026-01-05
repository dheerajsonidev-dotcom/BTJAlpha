namespace Zenvy.Application.Responses.Products.Categories;

public class CategoryResponse
{
    public int Id { get; set; }
    public Guid Uid { get; set; }
    public required string Name { get; set; } // e.g., "Men", "Topwear"
    public string Slug { get; set; } = string.Empty;
    public string? ImageUrl { get; set; }

    // --- Self-Referencing Logic ---
    public int? ParentId { get; set; } // Null = Root Category
}
