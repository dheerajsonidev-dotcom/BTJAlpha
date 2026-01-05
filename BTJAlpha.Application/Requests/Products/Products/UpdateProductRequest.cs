using Zenvy.Domain.Entities.Products;

namespace Zenvy.Application.Requests.Products.Products;

public class UpdateProductRequest
{
    public int Id { get; set; }
    public Guid Uid { get; set; }
    public required string Name { get; set; }
    public string Slug { get; set; } // SEO Slug
    public string Description { get; set; } = string.Empty; // HTML Content
    public bool IsActive { get; set; } = true;
    public string Gender { get; set; } = "Men"; // Men, Women, Unisex

    // --- Direct Relationships (Foreign Keys) ---
    // This makes SQL queries extremely fast compared to generic attributes

    public int BrandId { get; set; }
    public virtual Brand? Brand { get; set; }

    public int CategoryId { get; set; }

    public int? FabricId { get; set; }
    

    // --- Navigation ---
    public virtual ICollection<ProductVariant> Variants { get; set; } = new List<ProductVariant>();
    public virtual ICollection<ProductImage> Images { get; set; } = new List<ProductImage>();


}
