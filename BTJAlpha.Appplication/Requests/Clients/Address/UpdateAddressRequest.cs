
namespace BTJAlpha.Application.Requests.Clients.Address;

public class UpdateAddressRequest
{
    public Guid? Id { get; set; } // Null for new addresses
    public Guid ClientId { get; set; }
    public string Street { get; set; } = null!;
    public string Area { get; set; } = null!;
    public string City { get; set; } = null!;
    public string State { get; set; } = null!;
    public string Country { get; set; } = null!;
    public int Pincode { get; set; }

}
