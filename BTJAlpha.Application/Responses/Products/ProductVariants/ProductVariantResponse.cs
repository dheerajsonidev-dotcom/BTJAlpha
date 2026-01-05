using System.ComponentModel.DataAnnotations.Schema;

namespace Zenvy.Application.Responses.Products.ProductVariants;

public class ProductVariantResponse
{
    public Guid Uid { get; set; }
    public int ProductId { get; set; }

    // --- The "Myntra" Combination ---
    public int ColorId { get; set; }

    public int SizeId { get; set; }

    // --- SKU Details ---
    public string SKU { get; set; } = string.Empty; // Unique Code

    [Column(TypeName = "decimal(18,2)")]
    public decimal Price { get; set; } // Selling Price

    [Column(TypeName = "decimal(18,2)")]
    public decimal MRP { get; set; } // Maximum Retail Price (Crossed out)

    public int StockQuantity { get; set; }
    public bool IsInStock => StockQuantity > 0;
}
