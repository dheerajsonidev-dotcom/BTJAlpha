using System;
using System.ComponentModel.DataAnnotations;
using BTJAlpha.Domain.Entities.BaseEntity;
using BTJAlpha.Domain.Entities.Clients;
using BTJAlpha.Domain.Entities.KYC;
using BTJAlpha.Domain.Enums;

namespace BTJAlpha.Domain.Entities.KYC;

public class KYC : FullAuditableEntity<Guid>
{
    public Guid ClientId { get; set; }
    public Guid BankId { get; set; }

    public Client Client { get; set; }
    public Bank Bank { get; set; }  

    public KycStatus KycStatus { get; set; } = KycStatus.Pending;
    public string Notes { get; set; }

    public string CinNumber { get; set; }
    public string PanNumber { get; set; }
    public string GstNumber { get; set; }
}
