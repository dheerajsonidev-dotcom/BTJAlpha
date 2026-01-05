namespace Zenvy.Application.Requests.Products.Size
{
    public class CreateSizeRequest
    {
        public Guid Uid { get; set; } = Guid.NewGuid();
        public required string Name { get; set; } // e.g., "S", "M", "42", "44"
        public int SortOrder { get; set; } // 1, 2, 3 (Used to display buttons in order)
        public string SizeType { get; set; } = "Apparel"; // "Apparel", "Footwear"
    }
}




