using System;
using System.Collections.Generic;
using System.Text;
using BTJAlpha.Domain.Entities.BaseEntity;

namespace BTJAlpha.Domain.Entities.Client
{
    public class Address : FullAuditableEntity<int>
    {
        public int ClientId { get; set; }
        public Guid Uid { get; set; }
        public string Street { get; set; }
        public string Area { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string Country { get; set; }
        public int Pincode { get; set; }
    }
}
