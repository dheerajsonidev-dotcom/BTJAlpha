using System;
using System.Collections.Generic;
using System.Text;
using BTJAlpha.Domain.Entities.BaseEntity;

namespace BTJAlpha.Domain.Entities.Clients;

public class Client : FullAuditableEntity<int>
{
    public int Id { get; set; }
    public Guid Uid { get; set; }
    public string Name { get; set; }
    public string Company { get; set; }
    public string PhoneNumber { get; set; }
    public string Email { get; set; }
    public virtual ICollection<Address> Addresses { get; set; }
}
