using BTJAlpha.Domain.Entities.BaseEntity;
using BTJAlpha.Domain.Entities.Clients;
using BTJAlpha.Domain.Entities.Invoices;
using BTJAlpha.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace BTJAlpha.Domain.Entities.Projects;

public class Project : FullAuditableEntity<Guid>
{
    public string Name { get; set; }
    public string Description { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime? EstimatedCompletionDate { get; set; }
    public DateTime? ActualCompletionDate { get; set; }

    public ProjectStatus Status { get; set; }
    public BillingType BillingType { get; set; }
    public decimal TotalContractValue { get; set; }

    public Guid ClientId { get; set; }
    public Client Client { get; set; }

    public ICollection<ProjectMilestone> Milestones { get; set; } = new List<ProjectMilestone>();
    public ICollection<Invoice> Invoices { get; set; } = new List<Invoice>();
}
