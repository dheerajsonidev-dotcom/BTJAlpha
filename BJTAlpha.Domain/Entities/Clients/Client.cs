using BTJAlpha.Domain.Entities.BaseEntity;
using BTJAlpha.Domain.Entities.Invoices;
using BTJAlpha.Domain.Entities.KYCs;
using BTJAlpha.Domain.Entities.Meetings;
using BTJAlpha.Domain.Entities.Projects;

namespace BTJAlpha.Domain.Entities.Clients;

public class Client : FullAuditableEntity<Guid>
{
    public string Name { get; set; }
    public string Company { get; set; }
    public string PhoneNumber { get; set; }
    public string Email { get; set; }
    public bool IsActive { get; set; } = true;

    // Relationships
    public Guid? AddressId { get; set; }
    public Address Address { get; set; }
    public Guid? KycId { get; set; }
    public KYC Kyc { get; set; }
    public ICollection<Project> Projects { get; set; } = new List<Project>();
    public ICollection<Invoice> Invoices { get; set; } = new List<Invoice>();
    public virtual ICollection<Meeting> Meetings { get; set; } = new List<Meeting>();
}
