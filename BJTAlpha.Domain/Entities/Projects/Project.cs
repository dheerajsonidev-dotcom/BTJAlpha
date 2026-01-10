using System;
using System.Collections.Generic;
using System.Text;
using BTJAlpha.Domain.Entities.BaseEntity;

namespace BTJAlpha.Domain.Entities.Projects;

public class Project : FullAuditableEntity<Guid>
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public string Duration { get; set; }
    public string CompletionDate { get; set; }
    public string StartDate { get; set; }
    public bool IsActive { get; set; }
}
