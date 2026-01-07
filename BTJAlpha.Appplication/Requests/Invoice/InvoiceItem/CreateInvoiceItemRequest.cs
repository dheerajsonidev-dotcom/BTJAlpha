

namespace BTJAlpha.Application.Requests.Invoice.InvoiceItem;


public class CreateInvoiceItemRequest
{
    public Guid Uid { get; set; } = Guid.NewGuid();
    public int InvoiceId { get; set; }
    public required string Service { get; set; }
    public required string Detail { get; set; }
    public required string Cost { get; set; }
  

}
