namespace Zenvy.Application.Requests.Products.Fabric
{
    public class CreateFabricRequest
    {
        public Guid Uid { get; set; }=Guid.NewGuid();
        public required string Name { get; set; } // e.g., "Cotton", "Denim", "Taslon"
        public string Description { get; set; } = string.Empty;
    }
}
