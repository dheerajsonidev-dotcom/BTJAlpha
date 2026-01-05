namespace Zenvy.Application.Requests.Products.Fabric

{
    public class UpdateFabricRequest
    {
        public int Id { get; internal set; }
        public Guid Uid { get; set; }
        public required string Name { get; set; } // e.g., "Cotton", "Denim", "Taslon"
        public string Description { get; set; } = string.Empty;
    }
}
