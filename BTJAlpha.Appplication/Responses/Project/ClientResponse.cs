using BTJAlpha.Domain.Entities.Projects;

namespace BTJAAlpha.Application.Responses.Project;

public class ProjectResponse
{
    public Guid Id { get; set; }
    public required string Name { get; set; }
    public string Description { get; set; }
    public string Duration { get; set; } 
    public string CompletionDate { get; set; } 
    public string StartDate { get; set; } 
   
}
