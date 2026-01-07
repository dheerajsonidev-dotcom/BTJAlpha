

using BTJAlpha.Application.Requests.Client.Address;
using BTJAlpha.Application.Requests.Client;

namespace BTJAlpha.Application.Requests.Client;

public class CreateClientRequest
{
    public Guid Uid { get; set; } = Guid.NewGuid();
    public required string Name { get; set; }
    public string Company { get; set; } 
    public int PhoneNo { get; set; } 
    public string Email { get; set; } 
    

    public List<CreateAddressRequest> Addresses { get; set; }
    //public List<ProductImage> Images { get; set; } = new List<ProductImage>();

}
