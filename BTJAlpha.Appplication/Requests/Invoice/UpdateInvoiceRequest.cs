using BTJAlpha.Application.Requests.Invoice.InvoiceItem;
using BTJAlpha.Domain.Enums;

namespace BTJAlpha.Application.Requests.Invoice;

public class UpdateInvoiceRequest
{
    public Guid Id { get; set; }
    public Guid ClientId { get; set; }
    public Guid ProjectId { get; set; }
    public DateTime IssueDate { get; set; }
    public DateTime? DueDate { get; set; }
    public InvoiceStatus Status { get; set; }

    // 🔥 IMPORTANT
    public List<UpdateInvoiceItemRequest> InvoiceItems { get; set; } = new();
}
