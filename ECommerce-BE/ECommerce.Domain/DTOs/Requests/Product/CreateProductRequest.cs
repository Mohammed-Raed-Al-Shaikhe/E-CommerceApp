namespace ECommerce.Domain.DTOs.Requests.Product;
public class CreateProductRequest
{
    public string NameEn { get; set; } = string.Empty;
    public string NameAr { get; set; } = string.Empty;
    public string DescriptionEn { get; set; } = string.Empty;
    public string DescriptionAr { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public decimal TaxPercentage { get; set; }
    public int CategoryId { get; set; }
    public int BrandId { get; set; }
    public bool IsAvailable { get; set; } = true;
    public List<ProductImageRequest> Images { get; set; } = [];
}
public class UpdateProductRequest : CreateProductRequest { }
public class ProductImageRequest { public string ImageUrl { get; set; } = string.Empty; public bool IsDefault { get; set; } }
