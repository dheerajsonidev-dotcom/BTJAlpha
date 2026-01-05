namespace Zenvy.Application.Responses.Products.Colors;

public class ColorResponse
{
    public int Id { get; internal set; }
    public Guid Uid { get; set; }
    public required string Name { get; set; } // e.g., "Navy Blue"
    public string HexCode { get; set; } = string.Empty; // e.g., "#000080"
}