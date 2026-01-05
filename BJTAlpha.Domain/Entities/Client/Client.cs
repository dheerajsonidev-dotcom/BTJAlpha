using System;
using System.Collections.Generic;
using System.Text;
using BTJAlpha.Domain.Entities.BaseEntity;

namespace BTJAlpha.Domain.Entities.Client
{
    public class Client : FullAuditableEntity<int>
    {
        public int Id { get; set; }
        public Guid Uid { get; set; }
        public string Name { get; set; }
        public string Company { get; set; }
        public string PhoneNo { get; set; }
        public string Email { get; set; }
        public virtual ICollection<Address> Address { get; set; }
    }
}
