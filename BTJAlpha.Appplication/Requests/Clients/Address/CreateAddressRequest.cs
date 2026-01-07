
namespace BTJAlpha.Application.Requests.Clients.Address;

public class CreateAddressRequest
{
    public Guid Uid { get; set; } = Guid.NewGuid();
    public int ClientId { get; set; }
    public string Street { get; set; }
    public string Area { get; set; }
    public string City { get; set; }
    public string State { get; set; }
    public string Country { get; set; }
    public int Pincode { get; set; }

}
