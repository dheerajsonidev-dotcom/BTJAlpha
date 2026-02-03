using BTJAlpha.Domain.Entities.BaseEntity;

namespace BTJAlpha.Domain.Entities.KYCs;

public class Bank : FullAuditableEntity<Guid>
{

    public string BankName { get; set; }

    public string AccountHolderName { get; set; }

    public string AccountNumber { get; set; } 

    public string IfscOrSwiftCode { get; set; }
}

