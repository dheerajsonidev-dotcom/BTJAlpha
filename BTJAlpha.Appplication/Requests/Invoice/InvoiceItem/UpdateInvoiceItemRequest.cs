namespace BTJAlpha.Application.Requests.Invoice.InvoiceItem;


public class UpdateInvoiceItemRequest
{
    public int Id { get; set; }
    public Guid Uid { get; set; }
    public int InvoiceId { get; set; }
    public required string Service { get; set; }
    public required string Detail { get; set; }
    public required string Cost { get; set; }


}
