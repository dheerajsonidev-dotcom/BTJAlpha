using BTJAlpha.Domain.Entities.BaseEntity;

namespace BTJAlpha.Domain.Entities.Clients;

public class Address : FullAuditableEntity<Guid>
{
    public string Street { get; set; }
    public string Area { get; set; }
    public string City { get; set; }
    public string State { get; set; }
    public string Country { get; set; }
    public int Pincode { get; set; }
}
