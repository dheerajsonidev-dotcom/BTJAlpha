using BTJAlpha.Domain.Entities.Projects;

namespace BTJAAlpha.Application.Responses.Project;

public class ProjectResponse
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime? EstimatedCompletionDate { get; set; }
    public DateTime? ActualCompletionDate { get; set; }
    public string Status { get; set; } // Enum as string
    public string BillingType { get; set; } // Enum as string
    public decimal TotalContractValue { get; set; }

    public Guid ClientId { get; set; }
    public string ClientName { get; set; } // For the UI table

}
