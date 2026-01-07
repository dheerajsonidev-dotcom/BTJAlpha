using BTJAlpha.Application.Requests.Project;

namespace BTJAlpha.Application.Requests.Clients;

public class UpdateClientRequest
{
    public int Id { get; set; }
    public Guid Uid { get; set; }
    public required string Name { get; set; }
    public string Company { get; set; } 
    public string Email { get; set; } 
    public string PhoneNumber { get; set; } 

    // --- Navigation ---
    public  List<CreateProjectRequest> Projects { get; set; } = new List<CreateProjectRequest>();


}
