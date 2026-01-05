namespace Zenvy.Application.Requests.Products.Brands;

public class CreateBrandRequest
{
    public Guid Uid { get; set; }=Guid.NewGuid();
    public required string Name { get; set; } // e.g., "Nike", "Showoff"
    public string Slug { get; set; } = string.Empty;
    public string? LogoUrl { get; set; }
    public bool IsActive { get; set; } = true;
}
