using System.ComponentModel.DataAnnotations.Schema;

namespace BTJAlpha.Application.Responses.Clients.Address;

public class AddressResponse
{
    public Guid Id { get; set; }
    public Guid ClientId { get; set; }

    // --- SKU Details ---

    public string Street { get; set; }
    public string Area { get; set; }
    public string City { get; set; }
    public string State { get; set; }
    public string Pincode { get; set; }
    public string Country { get; set; }
}
