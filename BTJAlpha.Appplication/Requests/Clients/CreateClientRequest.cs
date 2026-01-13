using BTJAlpha.Application.Requests.Clients.Address;

namespace BTJAlpha.Application.Requests.Clients;

public class CreateClientRequest
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public required string Name { get; set; }
    public string Company { get; set; } 
    public string PhoneNumber { get; set; } 
    public string Email { get; set; } 
    

    public List<CreateAddressRequest> Address { get; set; }
    //public List<ProductImage> Images { get; set; } = new List<ProductImage>();

}
