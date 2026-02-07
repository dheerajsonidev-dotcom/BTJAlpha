using BTJAlpha.Application.Requests.Clients.Address;
using BTJAlpha.Application.Requests.Kyc;

namespace BTJAlpha.Application.Requests.Clients;

public class CreateClientRequest
{
    public Guid? Id { get; set; }
    public required string Name { get; set; }
    public string Company { get; set; } 
    public string PhoneNumber { get; set; } 
    public string Email { get; set; }

    public CreateAddressRequest Address { get; set; }
    public CreateKycRequest Kyc { get; set; }



}
