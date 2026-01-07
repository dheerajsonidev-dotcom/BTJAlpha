using System.ComponentModel.DataAnnotations.Schema;

namespace BTJAlpha.Application.Responses.Clients.Address;

public class AddressResponse
{
    public Guid Uid { get; set; }
    public int ClientId { get; set; }

    // --- SKU Details ---

    public string Street { get; set; }
    public string Area { get; set; }
    public string City { get; set; }
    public string State { get; set; }
    public string Country { get; set; }
}
