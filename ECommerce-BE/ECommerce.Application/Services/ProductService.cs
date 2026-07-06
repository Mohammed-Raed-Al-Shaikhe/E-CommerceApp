using ECommerce.Application.Interfaces;
using ECommerce.Application.Interfaces.Repositories;
using ECommerce.Domain.DTOs.Requests.Product;
using ECommerce.Domain.DTOs.Responses;
using ECommerce.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Application.Services;

public class ProductService : IProductService
{
    private readonly IUnitOfWork _uow;
    public ProductService(IUnitOfWork uow) => _uow = uow;

    public async Task<ApiResponse<List<ProductResponse>>> GetAllAsync(int? categoryId, int? brandId, bool? isAvailable, string? userId)
    {
        var query = FullQuery();
        if (categoryId.HasValue) query = query.Where(p => p.CategoryId == categoryId.Value);
        if (brandId.HasValue) query = query.Where(p => p.BrandId == brandId.Value);
        if (isAvailable.HasValue) query = query.Where(p => p.IsAvailable == isAvailable.Value);
        var wishlistIds = await GetWishlistIds(userId);
        var list = await query.Select(p => Map(p, wishlistIds)).ToListAsync();
        return ApiResponse<List<ProductResponse>>.Ok(list);
    }

    public async Task<ApiResponse<ProductResponse>> GetByIdAsync(int id, string? userId)
    {
        var p = await FullQuery().FirstOrDefaultAsync(p => p.Id == id);
        if (p == null) return ApiResponse<ProductResponse>.Fail("Product not found.");
        var wishlistIds = await GetWishlistIds(userId);
        return ApiResponse<ProductResponse>.Ok(Map(p, wishlistIds));
    }

    public async Task<ApiResponse<List<ProductResponse>>> SearchAsync(string keyword, string? userId)
    {
        var lower = keyword.ToLower();
        var wishlistIds = await GetWishlistIds(userId);
        var list = await FullQuery()
            .Where(p => p.NameEn.ToLower().Contains(lower) || p.NameAr.Contains(keyword) || p.DescriptionEn.ToLower().Contains(lower))
            .Select(p => Map(p, wishlistIds)).ToListAsync();
        return ApiResponse<List<ProductResponse>>.Ok(list);
    }

    public async Task<ApiResponse<List<ProductResponse>>> GetByCategoryAsync(int categoryId, string? userId)
        => await GetAllAsync(categoryId, null, true, userId);

    public async Task<ApiResponse<List<ProductResponse>>> GetRelatedAsync(int productId, string? userId)
    {
        var product = await _uow.Products.GetByIdAsync(productId);
        if (product == null) return ApiResponse<List<ProductResponse>>.Fail("Not found.");
        var wishlistIds = await GetWishlistIds(userId);
        var list = await FullQuery().Where(p => p.CategoryId == product.CategoryId && p.Id != productId).Take(10).Select(p => Map(p, wishlistIds)).ToListAsync();
        return ApiResponse<List<ProductResponse>>.Ok(list);
    }

    public async Task<ApiResponse<List<ReviewResponse>>> GetReviewsAsync(int productId)
    {
        var reviews = await _uow.Reviews.Query(r => r.ProductId == productId)
            .Include(r => r.Customer)
            .OrderByDescending(r => r.CreatedAt)
            .Select(r => new ReviewResponse { Id = r.Id, CustomerName = $"{r.Customer.FirstName} {r.Customer.LastName}", Rating = r.Rating, Feedback = r.Feedback, CreatedAt = r.CreatedAt })
            .ToListAsync();
        return ApiResponse<List<ReviewResponse>>.Ok(reviews);
    }

    public async Task<ApiResponse<ProductResponse>> CreateAsync(CreateProductRequest req, string modifiedBy)
    {
        var product = new Product
        {
            NameEn = req.NameEn, NameAr = req.NameAr, DescriptionEn = req.DescriptionEn, DescriptionAr = req.DescriptionAr,
            Price = req.Price, TaxPercentage = req.TaxPercentage, CategoryId = req.CategoryId, BrandId = req.BrandId,
            IsAvailable = req.IsAvailable, LastModifiedBy = modifiedBy, UpdatedAt = DateTime.UtcNow,
            Images = req.Images.Select(i => new ProductImage { ImageUrl = i.ImageUrl, IsDefault = i.IsDefault }).ToList()
        };
        await _uow.Products.AddAsync(product); await _uow.SaveChangesAsync();
        return ApiResponse<ProductResponse>.Ok(Map(product, []), "Created.");
    }

    public async Task<ApiResponse<ProductResponse>> UpdateAsync(int id, UpdateProductRequest req, string modifiedBy)
    {
        var product = await FullQuery().FirstOrDefaultAsync(p => p.Id == id);
        if (product == null) return ApiResponse<ProductResponse>.Fail("Not found.");
        product.NameEn = req.NameEn; product.NameAr = req.NameAr; product.DescriptionEn = req.DescriptionEn; product.DescriptionAr = req.DescriptionAr;
        product.Price = req.Price; product.TaxPercentage = req.TaxPercentage; product.CategoryId = req.CategoryId; product.BrandId = req.BrandId;
        product.IsAvailable = req.IsAvailable; product.LastModifiedBy = modifiedBy; product.UpdatedAt = DateTime.UtcNow;
        _uow.ProductImages.RemoveRange(product.Images);
        product.Images = req.Images.Select(i => new ProductImage { ImageUrl = i.ImageUrl, IsDefault = i.IsDefault }).ToList();
        _uow.Products.Update(product); await _uow.SaveChangesAsync();
        return ApiResponse<ProductResponse>.Ok(Map(product, []), "Updated.");
    }

    public async Task<ApiResponse<bool>> DeleteAsync(int id)
    {
        var p = await _uow.Products.GetByIdAsync(id);
        if (p == null) return ApiResponse<bool>.Fail("Not found.");
        _uow.Products.Remove(p); await _uow.SaveChangesAsync();
        return ApiResponse<bool>.Ok(true, "Deleted.");
    }

    private IQueryable<Product> FullQuery() =>
        _uow.Products.Query()
            .Include(p => p.Category).Include(p => p.Brand)
            .Include(p => p.Images).Include(p => p.Reviews);

    private async Task<HashSet<int>> GetWishlistIds(string? userId)
    {
        if (string.IsNullOrEmpty(userId)) return [];
        var ids = await _uow.Wishlists.Query(w => w.UserId == userId).Select(w => w.ProductId).ToListAsync();
        return ids.ToHashSet();
    }

    private static ProductResponse Map(Product p, HashSet<int> wishlistIds) => new()
    {
        Id = p.Id, NameEn = p.NameEn, NameAr = p.NameAr, DescriptionEn = p.DescriptionEn, DescriptionAr = p.DescriptionAr,
        Price = p.Price, TaxPercentage = p.TaxPercentage,
        CategoryId = p.CategoryId, CategoryName = p.Category?.NameEn ?? "",
        BrandId = p.BrandId, BrandName = p.Brand?.NameEn ?? "",
        IsAvailable = p.IsAvailable, DefaultImageUrl = p.Images?.FirstOrDefault(i => i.IsDefault)?.ImageUrl,
        ImageUrls = p.Images?.Select(i => i.ImageUrl).ToList() ?? [],
        AverageRating = p.Reviews?.Any() == true ? p.Reviews.Average(r => r.Rating) : 0,
        ReviewCount = p.Reviews?.Count ?? 0,
        UpdatedAt = p.UpdatedAt, LastModifiedBy = p.LastModifiedBy,
        IsInWishlist = wishlistIds.Contains(p.Id)
    };
}
