using BTJAlpha.Domain.Enums;

namespace BTJAlpha.Application.Requests.Invoice;

public class UpdateInvoiceRequest : CreateInvoiceRequest
{
    public Guid Id { get; set; }
    public InvoiceStatus Status { get; set; }
}
