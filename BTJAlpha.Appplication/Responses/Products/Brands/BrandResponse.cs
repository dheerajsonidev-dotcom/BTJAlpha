namespace Zenvy.Application.Responses.Products.Brands;

public class BrandResponse
{
    public int Id { get; set; }
    public Guid Uid { get; set; }
    public required string Name { get; set; } // e.g., "Nike", "Showoff"
    public string Slug { get; set; } = string.Empty;
    public string? LogoUrl { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; }
}
