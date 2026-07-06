using ECommerce.Application.Interfaces;
using ECommerce.Application.Interfaces.Repositories;
using ECommerce.Domain.DTOs.Responses;
using ECommerce.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Application.Services;

public class WishlistService : IWishlistService
{
    private readonly IUnitOfWork _uow;
    public WishlistService(IUnitOfWork uow) => _uow = uow;

    public async Task<ApiResponse<List<ProductResponse>>> GetAsync(string userId)
    {
        var wishlistIds = await _uow.Wishlists.Query(w => w.UserId == userId).Select(w => w.ProductId).ToListAsync();
        var products = await _uow.Products.Query(p => wishlistIds.Contains(p.Id))
            .Include(p => p.Category).Include(p => p.Brand).Include(p => p.Images).Include(p => p.Reviews)
            .ToListAsync();
        var idSet = wishlistIds.ToHashSet();
        var result = products.Select(p => MapProduct(p, idSet)).ToList();
        return ApiResponse<List<ProductResponse>>.Ok(result);
    }

    public async Task<ApiResponse<bool>> AddAsync(string userId, int productId)
    {
        if (await _uow.Wishlists.AnyAsync(w => w.UserId == userId && w.ProductId == productId))
            return ApiResponse<bool>.Ok(true, "Already in wishlist.");
        await _uow.Wishlists.AddAsync(new Wishlist { UserId = userId, ProductId = productId });
        await _uow.SaveChangesAsync();
        return ApiResponse<bool>.Ok(true, "Added to wishlist.");
    }

    public async Task<ApiResponse<bool>> RemoveAsync(string userId, int productId)
    {
        var item = await _uow.Wishlists.FirstOrDefaultAsync(w => w.UserId == userId && w.ProductId == productId);
        if (item == null) return ApiResponse<bool>.Fail("Not in wishlist.");
        _uow.Wishlists.Remove(item); await _uow.SaveChangesAsync();
        return ApiResponse<bool>.Ok(true, "Removed.");
    }

    public async Task<ApiResponse<bool>> ToggleAsync(string userId, int productId)
    {
        var exists = await _uow.Wishlists.AnyAsync(w => w.UserId == userId && w.ProductId == productId);
        return exists ? await RemoveAsync(userId, productId) : await AddAsync(userId, productId);
    }

    private static ProductResponse MapProduct(Product p, HashSet<int> wishlistIds) => new()
    {
        Id = p.Id, NameEn = p.NameEn, NameAr = p.NameAr, DescriptionEn = p.DescriptionEn, DescriptionAr = p.DescriptionAr,
        Price = p.Price, TaxPercentage = p.TaxPercentage, CategoryId = p.CategoryId, CategoryName = p.Category?.NameEn ?? "",
        BrandId = p.BrandId, BrandName = p.Brand?.NameEn ?? "", IsAvailable = p.IsAvailable,
        DefaultImageUrl = p.Images?.FirstOrDefault(i => i.IsDefault)?.ImageUrl,
        ImageUrls = p.Images?.Select(i => i.ImageUrl).ToList() ?? [],
        AverageRating = p.Reviews?.Any() == true ? p.Reviews.Average(r => r.Rating) : 0,
        ReviewCount = p.Reviews?.Count ?? 0, UpdatedAt = p.UpdatedAt, IsInWishlist = wishlistIds.Contains(p.Id)
    };
}
