using System;
using System.Collections.Generic;
using System.Text;
using BTJAlpha.Domain.Entities.BaseEntity;

namespace BTJAlpha.Domain.Entities.Clients;

public class Client : FullAuditableEntity<Guid>
{
    public string Name { get; set; }
    public string Company { get; set; }
    public string PhoneNumber { get; set; }
    public string Email { get; set; }
    public bool IsActive { get; set; } = true;
    //public Guid Id { get; set; }
    //public Address Address { get; set; }
    public ICollection<Address> Addresses { get; set; } = new List<Address>();
}
