using System;
using System.Collections.Generic;
using System.Text;
using BTJAlpha.Domain.Entities.BaseEntity;

namespace BTJAlpha.Domain.Entities.Invoice
{
    public class InvoiceItem : FullAuditableEntity<int>
    {
        public Guid Uid { get; set; }
        public int InvoiceId { get; set; }
        public string Service { get; set; }
        public string Detail { get; set; }
        public int Cost { get; set; }
            
    }
}
