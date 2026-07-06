namespace ECommerce.Domain.DTOs.Responses;
public class ProductResponse
{
    public int Id { get; set; }
    public string NameEn { get; set; } = string.Empty;
    public string NameAr { get; set; } = string.Empty;
    public string DescriptionEn { get; set; } = string.Empty;
    public string DescriptionAr { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public decimal TaxPercentage { get; set; }
    public decimal PriceWithTax => Price + (Price * TaxPercentage / 100);
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public int BrandId { get; set; }
    public string BrandName { get; set; } = string.Empty;
    public bool IsAvailable { get; set; }
    public string? DefaultImageUrl { get; set; }
    public List<string> ImageUrls { get; set; } = [];
    public double AverageRating { get; set; }
    public int ReviewCount { get; set; }
    public DateTime UpdatedAt { get; set; }
    public string? LastModifiedBy { get; set; }
    public bool IsInWishlist { get; set; }
}

public class ReviewResponse { public int Id { get; set; } public string CustomerName { get; set; } = string.Empty; public int Rating { get; set; } public string? Feedback { get; set; } public DateTime CreatedAt { get; set; } }
