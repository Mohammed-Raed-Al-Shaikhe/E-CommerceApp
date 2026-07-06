namespace ECommerce.Domain.DTOs.Requests.Category;
public class CreateCategoryRequest
{
    public string NameEn { get; set; } = string.Empty;
    public string NameAr { get; set; } = string.Empty;
    public string DescriptionEn { get; set; } = string.Empty;
    public string DescriptionAr { get; set; } = string.Empty;
    public string? ImageUrl { get; set; }
    public bool IsActive { get; set; } = true;
}
public class UpdateCategoryRequest : CreateCategoryRequest { }
