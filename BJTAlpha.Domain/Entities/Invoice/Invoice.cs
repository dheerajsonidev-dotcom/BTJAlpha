using BJTAlpha.Domain.Entities.Client;
using System;
using System.Collections.Generic;
using System.Text;
using BTJAlpha.Domain.Entities.BaseEntity;

namespace BTJAlpha.Domain.Entities.Invoice
{
    public class Invoice : FullAuditableEntity<int>
    {
      
            public int Id { get; set; }
            public Guid Uid { get; set; }
            public string Name { get; set; }
            public string Service { get; set; }
            public string Date { get; set; }
            public virtual ICollection<InvoiceItem> Items { get; set; }
       }
}
