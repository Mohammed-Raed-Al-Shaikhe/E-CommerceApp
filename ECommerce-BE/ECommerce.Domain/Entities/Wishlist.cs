namespace ECommerce.Domain.Entities;
public class Wishlist
{
    public string UserId { get; set; } = string.Empty;
    public int ProductId { get; set; }
    public DateTime AddedAt { get; set; } = DateTime.UtcNow;
    public ApplicationUser User { get; set; } = null!;
    public Product Product { get; set; } = null!;
}
