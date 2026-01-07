
namespace BTJAlpha.Application.Requests.Clients.Address;

public class UpdateAddressRequest
{
    public int Id { get; set; }
    public Guid Uid { get; set; }
    public int ClientId { get; set; }
    public string Street { get; set; }
    public string Area { get; set; }
    public string City { get; set; }
    public string State { get; set; }
    public string Country { get; set; }
    public int Pincode { get; set; }


}
