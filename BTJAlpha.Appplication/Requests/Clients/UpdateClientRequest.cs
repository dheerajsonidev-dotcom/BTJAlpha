using BTJAlpha.Application.Requests.Clients.Address;
using BTJAlpha.Application.Requests.Kyc;
using BTJAlpha.Application.Requests.Project;

namespace BTJAlpha.Application.Requests.Clients;

public class UpdateClientRequest
{
    public Guid? Id { get; set; }
    public required string Name { get; set; }
    public string Company { get; set; } 
    public string Email { get; set; } 
    public string PhoneNumber { get; set; } 

    // --- Navigation ---
    public UpdateAddressRequest Address { get; set; } = new UpdateAddressRequest();
    public UpdateKycRequest Kyc { get; set; } = new UpdateKycRequest();


}
