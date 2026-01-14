using BTJAlpha.Domain.Entities.BaseEntity;
using System;
using System.Collections.Generic;
using System.Text;

namespace BTJAlpha.Domain.Entities.Projects
{
    public class ProjectMilestone : FullAuditableEntity<Guid>
    {
        public Guid ProjectId { get; set; }
        public Project Project { get; set; }
        public string Title { get; set; }
        public decimal Amount { get; set; }
        public DateTime DueDate { get; set; }
        public bool IsCompleted { get; set; }
        public bool IsInvoiced { get; set; }
    }
}
