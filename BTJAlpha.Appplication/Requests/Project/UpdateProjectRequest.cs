using BTJAlpha.Domain.Entities.Project;

namespace BTJAlpha.Application.Requests.Project;

public class UpdateProjectRequest
{

    public int Id { get; set; }
    public Guid Uid { get; set; } = Guid.NewGuid();
    public required string Name { get; set; }
    public string Duration { get; set; }
    public string Description { get; set; } = string.Empty;
    public string CompletionDate { get; set; }
    public string StartDate { get; set; }


}
