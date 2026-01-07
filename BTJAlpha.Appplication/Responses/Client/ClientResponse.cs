using BTJAlpha.Application.Responses.Client.Address;
using BTJAlpha.Domain.Entities.Client;

namespace BTJAlpha.Application.Responses.Client;

public class ClientResponse
{
    public int Id { get; set; }
    public Guid Uid { get; set; }
    public required string Name { get; set; }
    public string CompanyName { get; set; } 
    public int PhoneNo { get; set; } 
    public string Email { get; set; } 


    // --- Navigation ---
    public virtual ICollection<AddressResponse> Address { get; set; } = new List<AddressResponse>();
}
