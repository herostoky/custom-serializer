using Demo.Generator;

namespace Demo.Domain.Entities;

[ToJsonSerializer]
internal partial class Address  
{
    public string Street { get; set; } = null!;
    public string City { get; set; } = null!;
    public string State { get; set; } = null!;
    public string Country { get; set; } = null!;
    public string PostalCode { get; set; } = null!;
}
