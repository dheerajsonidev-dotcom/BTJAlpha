using BTJAlpha.Domain.Entities.Projects;
using BTJAlpha.Domain.Enums;

namespace BTJAlpha.Application.Requests.Project;

public class UpdateProjectRequest : CreateProjectRequest
{
    public Guid Id { get; set; }
    public ProjectStatus Status { get; set; }
}
