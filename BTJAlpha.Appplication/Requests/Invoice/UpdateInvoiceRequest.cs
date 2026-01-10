using BTJAlpha.Application.Requests.Invoice.InvoiceItem;

namespace BTJAlpha.Application.Requests.Invoice;

public class UpdateInvoiceRequest
{
    public Guid Id { get; set; }
    public required string Name { get; set; }
    public string Service { get; set; }
    public string Date { get; set; }


    // --- Navigation ---
    public List<CreateInvoiceItemRequest> InvoiceItems { get; set; }



}
