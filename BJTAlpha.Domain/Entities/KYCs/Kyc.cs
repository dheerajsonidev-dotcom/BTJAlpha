using BTJAlpha.Domain.Entities.BaseEntity;
using BTJAlpha.Domain.Enums;

namespace BTJAlpha.Domain.Entities.KYCs;

public class KYC : FullAuditableEntity<Guid>
{
    public Guid? BankId { get; set; }
    public Bank Bank { get; set; }  

    public KycStatus KycStatus { get; set; } = KycStatus.Pending;
    public string Notes { get; set; }

    public string CinNumber { get; set; }
    public string PanNumber { get; set; }
    public string GstNumber { get; set; }
}
