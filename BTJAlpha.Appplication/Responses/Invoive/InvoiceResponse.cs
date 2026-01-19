using BTJAlpha.Application.Responses.Invoice.InvoiceItem;

namespace BTJAAlpha.Application.Responses.Invoice;

public class InvoiceResponse
{
    public Guid Id { get; set; }
    public required string Name { get; set; }
    public string Service { get; set; } // SEO Slug
    public DateTime IssueDate { get; set; }
    public DateTime DueDate { get; set; }

    // --- Direct Relationships (Foreign Keys) ---
    // This makes SQL queries extremely fast compared to generic attributes

    public Guid ClientId { get; set; }
    public string ClientName { get; set; }

    public Guid ProjectId { get; set; }
    public string ProjectName { get; set; }

   
    // --- Navigation ---
    public virtual ICollection<InvoiceItemResponse> InvoiceItems { get; set; } = new List<InvoiceItemResponse>();
}
