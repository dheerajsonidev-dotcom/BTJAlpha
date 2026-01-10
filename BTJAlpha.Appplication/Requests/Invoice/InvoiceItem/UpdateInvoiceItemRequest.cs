namespace BTJAlpha.Application.Requests.Invoice.InvoiceItem;


public class UpdateInvoiceItemRequest
{
    public Guid Id { get; set; }
    public int InvoiceId { get; set; }
    public required string Service { get; set; }
    public required string Detail { get; set; }
    public required string Cost { get; set; }


}
