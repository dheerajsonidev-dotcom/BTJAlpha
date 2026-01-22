using BTJAlpha.Application.Responses.Invoive.InvoiceItem;

public class InvoicePdfDto
{
    public string InvoiceNumber { get; set; }
    public DateTime IssueDate { get; set; }

    public string ClientName { get; set; }
    public string ClientCompany { get; set; }
    public string ClientAddress { get; set; }
    public List<InvoicePdfItemDto> Items { get; set; }

    public decimal SubTotal { get; set; }
    public decimal GstAmount { get; set; }
    public decimal Total { get; set; }

    public bool IsGstIncluded { get; set; }
}

