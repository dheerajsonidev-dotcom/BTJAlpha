using BTJAlpha.Application.Responses.Invoice.InvoiceItem;
using BTJAlpha.Domain.Entities.Invoice;

namespace BTJAAlpha.Application.Responses.Invoice;

public class InvoiceResponse
{
    public int Id { get; set; }
    public Guid Uid { get; set; }
    public required string Name { get; set; }
    public string Service { get; set; } // SEO Slug
    public string Date { get; set; } = string.Empty; // HTML Content

    // --- Direct Relationships (Foreign Keys) ---
    // This makes SQL queries extremely fast compared to generic attributes

    public int ClientId { get; set; }
    public string ClientName { get; set; }

    public int ProjectId { get; set; }
    public string ProjectName { get; set; }

   
    // --- Navigation ---
    public virtual ICollection<InvoiceItemResponse> Variants { get; set; } = new List<InvoiceItemResponse>();
}
