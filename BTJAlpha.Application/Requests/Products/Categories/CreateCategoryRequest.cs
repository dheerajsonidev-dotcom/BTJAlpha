using Zenvy.Domain.Entities.Products;

namespace Zenvy.Application.Requests.Products.Category;

public class CreateCategoryRequest
{
  
    public Guid Uid { get; set; } = Guid.NewGuid();
    public  string Name { get; set; } // e.g., "Men", "Topwear"
    public string Slug { get; set; } = string.Empty;
    public string? ImageUrl { get; set; }

    // --- Self-Referencing Logic ---
    public int? ParentId { get; set; } // Null = Root Category

}
