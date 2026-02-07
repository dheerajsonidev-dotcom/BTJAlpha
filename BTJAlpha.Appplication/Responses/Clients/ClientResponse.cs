using BTJAlpha.Application.Requests.Kyc;
using BTJAlpha.Application.Responses.Clients.Address;
using BTJAlpha.Application.Responses.Kyc;

namespace BTJAlpha.Application.Responses.Clients;

public class ClientResponse
{
    public Guid Id { get; set; }
    public required string Name { get; set; }
    public string Company { get; set; } 
    public string PhoneNumber { get; set; } 
    public string Email { get; set; } 


    // --- Navigation ---
    public AddressResponse Address { get; set; } = new AddressResponse();
    public KycResponse Kyc { get; set; } = new KycResponse();
}
