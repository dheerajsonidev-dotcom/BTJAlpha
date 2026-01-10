using BTJAlpha.Domain.Entities.Projects;

namespace BTJAlpha.Application.Requests.Project;

public class UpdateProjectRequest
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public required string Name { get; set; }
    public string Duration { get; set; }
    public string Description { get; set; } = string.Empty;
    public string CompletionDate { get; set; }
    public string StartDate { get; set; }


}
