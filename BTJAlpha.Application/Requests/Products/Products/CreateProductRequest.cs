

using Zenvy.Application.Requests.Products.ProductVariants;

namespace Zenvy.Application.Requests.Products.Products;

public class CreateProductRequest
{
    public Guid Uid { get; set; } = Guid.NewGuid();
    public required string Name { get; set; }
    public string Slug { get; set; } // SEO Slug
    public string Description { get; set; } = string.Empty; // HTML Content
    public bool IsActive { get; set; } = true;
    public string Gender { get; set; } = "Men"; // Men, Women, Unisex

    public int BrandId { get; set; }

    public int CategoryId { get; set; }
    public int? FabricId { get; set; }

    public List<CreateProductVariantRequest> Variants { get; set; }
    //public List<ProductImage> Images { get; set; } = new List<ProductImage>();

}
