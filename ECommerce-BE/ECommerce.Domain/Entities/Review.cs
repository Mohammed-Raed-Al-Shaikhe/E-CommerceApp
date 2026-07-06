namespace ECommerce.Domain.Entities;
public class Review
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public int ProductId { get; set; }
    public string CustomerId { get; set; } = string.Empty;
    public int Rating { get; set; }
    public string? Feedback { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public Order Order { get; set; } = null!;
    public Product Product { get; set; } = null!;
    public ApplicationUser Customer { get; set; } = null!;
}
