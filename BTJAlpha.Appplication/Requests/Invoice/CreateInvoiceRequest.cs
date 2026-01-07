

using Zenvy.Application.Requests.Invoice.InvoiceItem;

namespace Zenvy.Application.Requests.Invoice;

public class CreateInvoiceRequest
{
    public Guid Uid { get; set; } = Guid.NewGuid();
    public required string Name { get; set; }
    public string Service { get; set; } 
    public string Date { get; set; } 
   

    public List<CreateInvoiceItemRequest> InvoiceItems { get; set; }
    //public List<ProductImage> Images { get; set; } = new List<ProductImage>();

}
