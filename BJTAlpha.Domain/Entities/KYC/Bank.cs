using BTJAlpha.Domain.Entities.BaseEntity;
using BTJAlpha.Domain.Entities.Clients;
using BTJAlpha.Domain.Entities.KYC;
using System;
using System.ComponentModel.DataAnnotations;

namespace BTJAlpha.Domain.Entities.KYC;

public class Bank : FullAuditableEntity<Guid>
{
    // =========================
    // Relationship
    // =========================
    public Guid KycId { get; set; }
    public KYC Kyc { get; set; }

 
    public string BankName { get; set; }

    public string AccountHolderName { get; set; }

    public string AccountNumber { get; set; } 

    public string IfscOrSwiftCode { get; set; }
}

