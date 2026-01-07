using BTJAlpha.Domain.Entities.Invoice;
using Zenvy.Application.Requests.Invoice.InvoiceItem;

namespace BTJAlpha.Application.Requests.Invoice;

public class UpdateInvoiceItemRequest
{
    public int Id { get; set; }
    public Guid Uid { get; set; }
    public required string Name { get; set; }
    public string Service { get; set; }
    public string Date { get; set; }


    // --- Navigation ---
    public List<CreateInvoiceItemRequest> InvoiceItems { get; set; }



}
