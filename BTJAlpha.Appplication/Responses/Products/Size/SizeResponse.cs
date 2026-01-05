namespace Zenvy.Application.Responses.Products.Size;

public class SizeResponse
{
    public int Id { get; set; }
    public Guid Uid { get; set; }
    public required string Name { get; set; } // e.g., "Small", "Medium", "Large"
    public string SizeType { get; set; } = "Apparel"; // "Apparel", "Footwear"
    public int SortOrder { get; set; }
}