

namespace BTJAlpha.Application.Requests.Invoice.InvoiceItem;


public class CreateInvoiceItemRequest
{
    public Guid? Id { get; set; }
    public Guid? InvoiceId { get; set; }
    public required string Service { get; set; }
    public required string Detail { get; set; }
    public required int Cost { get; set; }
  

}
