using BTJAlpha.Domain.Entities.BaseEntity;
using BTJAlpha.Domain.Entities.Clients;
using BTJAlpha.Domain.Entities.Projects;
using BTJAlpha.Domain.Enums;

namespace BTJAlpha.Domain.Entities.Invoices;

public class Invoice : FullAuditableEntity<Guid>
{
    public string InvoiceNumber { get; set; }
    public DateTime IssueDate { get; set; }
    public DateTime? DueDate { get; set; }
    public InvoiceStatus Status { get; set; }

    public Guid ClientId { get; set; }
    public Client Client { get; set; }
    public Guid ProjectId { get; set; }
    public Project Project { get; set; }

    public ICollection<InvoiceItem> InvoiceItems { get; set; } = new List<InvoiceItem>();
    public ICollection<Payment> Payments { get; set; } = new List<Payment>();

    public decimal TotalAmount => InvoiceItems.Sum(x => x.Cost);
    public decimal AmountPaid => Payments.Sum(x => x.AmountReceived);
}
