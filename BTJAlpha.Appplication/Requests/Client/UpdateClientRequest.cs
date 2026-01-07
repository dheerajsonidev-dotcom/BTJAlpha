using BTJAlpha.Domain.Entities.Client;

namespace BTJAlpha.Application.Requests.Client;

public class UpdateClientRequest
{
    public int Id { get; set; }
    public Guid Uid { get; set; }
    public required string Name { get; set; }
    public string Company { get; set; } 
    public string Email { get; set; } 
    public int PhoneNo { get; set; } 


    

    // --- Navigation ---
    public virtual ICollection<Address> Variants { get; set; } = new List<Address>();


}
