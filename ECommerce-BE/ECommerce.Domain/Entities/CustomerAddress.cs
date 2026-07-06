namespace ECommerce.Domain.Entities;
public class CustomerAddress
{
    public int Id { get; set; }
    public string UserId { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string Street { get; set; } = string.Empty;
    public string BuildingNumber { get; set; } = string.Empty;
    public bool IsDefault { get; set; }
    public ApplicationUser User { get; set; } = null!;
}
