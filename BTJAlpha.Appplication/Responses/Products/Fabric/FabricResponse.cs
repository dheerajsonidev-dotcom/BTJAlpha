namespace Zenvy.Application.Responses.Products.Fabric;
public class FabricResponse
{
    public object Id { get; internal set; }
    public Guid Uid { get; set; }
    public required string Name { get; set; } // e.g., "Cotton", "Denim", "Taslon"
    public string Description { get; set; } = string.Empty;
}
