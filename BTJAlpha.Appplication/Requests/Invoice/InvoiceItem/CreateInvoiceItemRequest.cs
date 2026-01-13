

namespace BTJAlpha.Application.Requests.Invoice.InvoiceItem;


public class CreateInvoiceItemRequest
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid InvoiceId { get; set; } = Guid.NewGuid();
    public required string Service { get; set; }
    public required string Detail { get; set; }
    public required int Cost { get; set; }
  

}
