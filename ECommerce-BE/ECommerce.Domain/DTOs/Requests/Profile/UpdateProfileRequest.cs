namespace ECommerce.Domain.DTOs.Requests.Profile;
public class UpdateProfileRequest { public string FirstName { get; set; } = string.Empty; public string LastName { get; set; } = string.Empty; public string PhoneNumber { get; set; } = string.Empty; }
public class AddAddressRequest { public string City { get; set; } = string.Empty; public string Street { get; set; } = string.Empty; public string BuildingNumber { get; set; } = string.Empty; public bool IsDefault { get; set; } }
