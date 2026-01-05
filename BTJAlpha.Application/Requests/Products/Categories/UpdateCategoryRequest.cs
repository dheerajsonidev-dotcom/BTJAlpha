using Zenvy.Domain.Entities.Products;

namespace Zenvy.Application.Requests.Products.Category;

public class UpdateCategoryRequest
{
    public int Id { get; set; }
    public Guid Uid { get; set; }
    public required string Name { get; set; } // e.g., "Men", "Topwear"
    public string Slug { get; set; } = string.Empty;
    public string? ImageUrl { get; set; }

    // --- Self-Referencing Logic ---
    public int? ParentId { get; set; } // Null = Root Category
    public virtual UpdateCategoryRequest? Parent { get; set; }

    
}
