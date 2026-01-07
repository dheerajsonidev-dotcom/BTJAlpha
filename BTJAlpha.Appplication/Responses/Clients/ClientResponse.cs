using BTJAlpha.Application.Responses.Clients.Address;

namespace BTJAlpha.Application.Responses.Clients;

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
