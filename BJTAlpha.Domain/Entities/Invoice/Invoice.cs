using BTJAlpha.Domain.Entities.BaseEntity;

namespace BTJAlpha.Domain.Entities.Invoice;

public class Invoice : FullAuditableEntity<int>
{

        public Guid Uid { get; set; }
        public string Name { get; set; }
        public string Service { get; set; }
        public string Date { get; set; }
        public ICollection<InvoiceItem> Items { get; set; } = new List<InvoiceItem>();
}
