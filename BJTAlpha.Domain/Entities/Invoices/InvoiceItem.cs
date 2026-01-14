using BTJAlpha.Domain.Entities.BaseEntity;

namespace BTJAlpha.Domain.Entities.Invoices;

public class InvoiceItem : FullAuditableEntity<Guid>
{
    public Guid InvoiceId { get; set; }
    public Invoice Invoice { get; set; }
    public string Service { get; set; }
    public string Detail { get; set; }
    public int Cost { get; set; }
        
}
