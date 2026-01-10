using BTJAlpha.Domain.Entities.BaseEntity;
using BTJAlpha.Domain.Entities.Clients;
using BTJAlpha.Domain.Entities.Projects;

namespace BTJAlpha.Domain.Entities.Invoice;

public class Invoice : FullAuditableEntity<Guid>
{
    public string InvoiceNumber { get; set; }
    public string Service { get; set; }
    public string InvoiceDate { get; set; }
    public Guid ClientId { get; set; }
    public Client Client { get; set; }
    public Guid ProjectId { get; set; }
    public Project Project { get; set; }
    public ICollection<InvoiceItem> Items { get; set; } = new List<InvoiceItem>();
}
