using BTJAlpha.Application.Responses.Clients.Address;

namespace BTJAlpha.Application.Responses.Clients;

public class ClientResponse
{
    public Guid Id { get; set; }
    public required string Name { get; set; }
    public string Company { get; set; } 
    public string PhoneNumber { get; set; } 
    public string Email { get; set; } 


    // --- Navigation ---
    public ICollection<AddressResponse> Addresses { get; set; } = new List<AddressResponse>();
}
