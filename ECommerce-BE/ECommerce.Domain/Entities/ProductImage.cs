namespace ECommerce.Domain.Entities;
public class ProductImage
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public string ImageUrl { get; set; } = string.Empty;
    public bool IsDefault { get; set; } = false;
    public Product Product { get; set; } = null!;
}
