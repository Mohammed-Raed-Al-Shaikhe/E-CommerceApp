using ECommerce.Application.Interfaces;
using ECommerce.Application.Interfaces.Repositories;
using ECommerce.Domain.DTOs.Requests.Brand;
using ECommerce.Domain.DTOs.Responses;
using ECommerce.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Application.Services;

public class BrandService : IBrandService
{
    private readonly IUnitOfWork _uow;
    public BrandService(IUnitOfWork uow) => _uow = uow;

    public async Task<ApiResponse<List<BrandResponse>>> GetAllAsync(bool? isActive = null)
    {
        var query = _uow.Brands.Query();
        if (isActive.HasValue) query = query.Where(b => b.IsActive == isActive.Value);
        var list = await query.Include(b => b.Products).Select(b => Map(b)).ToListAsync();
        return ApiResponse<List<BrandResponse>>.Ok(list);
    }

    public async Task<ApiResponse<BrandResponse>> GetByIdAsync(int id)
    {
        var b = await _uow.Brands.Query(b => b.Id == id).Include(b => b.Products).FirstOrDefaultAsync();
        return b == null ? ApiResponse<BrandResponse>.Fail("Not found.") : ApiResponse<BrandResponse>.Ok(Map(b));
    }

    public async Task<ApiResponse<BrandResponse>> CreateAsync(CreateBrandRequest req)
    {
        var b = new Brand { NameEn = req.NameEn, NameAr = req.NameAr, ImageUrl = req.ImageUrl, IsActive = req.IsActive };
        await _uow.Brands.AddAsync(b); await _uow.SaveChangesAsync();
        return ApiResponse<BrandResponse>.Ok(Map(b), "Created.");
    }

    public async Task<ApiResponse<BrandResponse>> UpdateAsync(int id, UpdateBrandRequest req)
    {
        var b = await _uow.Brands.GetByIdAsync(id);
        if (b == null) return ApiResponse<BrandResponse>.Fail("Not found.");
        b.NameEn = req.NameEn; b.NameAr = req.NameAr; b.ImageUrl = req.ImageUrl; b.IsActive = req.IsActive;
        _uow.Brands.Update(b); await _uow.SaveChangesAsync();
        return ApiResponse<BrandResponse>.Ok(Map(b), "Updated.");
    }

    public async Task<ApiResponse<bool>> DeleteAsync(int id)
    {
        var b = await _uow.Brands.GetByIdAsync(id);
        if (b == null) return ApiResponse<bool>.Fail("Not found.");
        _uow.Brands.Remove(b); await _uow.SaveChangesAsync();
        return ApiResponse<bool>.Ok(true, "Deleted.");
    }

    private static BrandResponse Map(Brand b) => new() { Id = b.Id, NameEn = b.NameEn, NameAr = b.NameAr, ImageUrl = b.ImageUrl, IsActive = b.IsActive, ProductCount = b.Products?.Count ?? 0 };
}
