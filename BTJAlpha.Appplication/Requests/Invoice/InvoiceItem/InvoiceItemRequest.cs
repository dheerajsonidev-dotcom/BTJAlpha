

namespace BTJAlpha.Application.Requests.Invoice.InvoiceItem;


public class InvoiceItemRequest
{
    public Guid? Id { get; set; } // Null for new items
    public string Service { get; set; } = null!;
    public string Detail { get; set; } = null!;
    public int Cost { get; set; }

}
