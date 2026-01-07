

using Zenvy.Application.Requests.Products.ProductVariants;

namespace Zenvy.Application.Requests.Project;

public class CreateProjectRequest
{
    public Guid Uid { get; set; } = Guid.NewGuid();
    public required string Name { get; set; }
    public string Duration { get; set; } 
    public string Description { get; set; } = string.Empty; 
    public string CompletionDate { get; set; }
    public string StartDate { get; set; } 

}
