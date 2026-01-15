
using BTJAlpha.Domain.Enums;

namespace BTJAlpha.Application.Requests.Project;

public class CreateProjectRequest
{
    public required string Name { get; set; }
    public string Description { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public DateTime? EstimatedCompletionDate { get; set; }
    public decimal TotalContractValue { get; set; }
    public BillingType BillingType { get; set; }
    public Guid ClientId { get; set; }
}