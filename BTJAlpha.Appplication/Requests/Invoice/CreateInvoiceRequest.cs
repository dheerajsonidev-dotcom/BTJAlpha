using BTJAlpha.Application.Requests.Invoice.InvoiceItem;

namespace BTJAlpha.Application.Requests.Invoice;

public class CreateInvoiceRequest
{
    public Guid ClientId { get; set; }
    public Guid ProjectId { get; set; }
    public DateTime IssueDate { get; set; } = DateTime.UtcNow;
    public DateTime? DueDate { get; set; }
    public List<InvoiceItemRequest> InvoiceItems { get; set; } = new();

}
