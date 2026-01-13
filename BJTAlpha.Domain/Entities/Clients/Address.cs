using System;
using System.Collections.Generic;
using System.Text;
using BTJAlpha.Domain.Entities.BaseEntity;

namespace BTJAlpha.Domain.Entities.Clients;

public class Address : FullAuditableEntity<Guid>
{
    public Guid ClientId { get; set; }
    public Client Client { get; set; }
    public string Street { get; set; }
    public string Area { get; set; } 
    public string City { get; set; }
    public string State { get; set; }
    public string Country { get; set; }
    public int Pincode { get; set; }
}
