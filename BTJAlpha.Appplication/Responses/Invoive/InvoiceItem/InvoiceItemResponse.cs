using System.ComponentModel.DataAnnotations.Schema;

namespace BTJAlpha.Application.Responses.Invoice.InvoiceItem;

public class InvoiceItemResponse
{
    public Guid Uid { get; set; }
    public int InviceId { get; set; }

    public string Service { get; set; }
    public string Detail { get; set; }
    public int Cost { get; set; }
}
