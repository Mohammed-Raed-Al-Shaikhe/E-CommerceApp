using ECommerce.Application.Interfaces;
using ECommerce.Application.Interfaces.Repositories;
using ECommerce.Domain.DTOs.Requests.Category;
using ECommerce.Domain.DTOs.Responses;
using ECommerce.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Application.Services;

public class CategoryService : ICategoryService
{
    private readonly IUnitOfWork _uow;
    public CategoryService(IUnitOfWork uow) => _uow = uow;

    public async Task<ApiResponse<List<CategoryResponse>>> GetAllAsync(bool? isActive = null)
    {
        var query = _uow.Categories.Query();
        if (isActive.HasValue) query = query.Where(c => c.IsActive == isActive.Value);
        var list = await query.Include(c => c.Products).Select(c => Map(c)).ToListAsync();
        return ApiResponse<List<CategoryResponse>>.Ok(list);
    }

    public async Task<ApiResponse<CategoryResponse>> GetByIdAsync(int id)
    {
        var c = await _uow.Categories.Query(c => c.Id == id).Include(c => c.Products).FirstOrDefaultAsync();
        return c == null ? ApiResponse<CategoryResponse>.Fail("Not found.") : ApiResponse<CategoryResponse>.Ok(Map(c));
    }

    public async Task<ApiResponse<CategoryResponse>> CreateAsync(CreateCategoryRequest req)
    {
        var c = new Category { NameEn = req.NameEn, NameAr = req.NameAr, DescriptionEn = req.DescriptionEn, DescriptionAr = req.DescriptionAr, ImageUrl = req.ImageUrl, IsActive = req.IsActive };
        await _uow.Categories.AddAsync(c); await _uow.SaveChangesAsync();
        return ApiResponse<CategoryResponse>.Ok(Map(c), "Created.");
    }

    public async Task<ApiResponse<CategoryResponse>> UpdateAsync(int id, UpdateCategoryRequest req)
    {
        var c = await _uow.Categories.GetByIdAsync(id);
        if (c == null) return ApiResponse<CategoryResponse>.Fail("Not found.");
        c.NameEn = req.NameEn; c.NameAr = req.NameAr; c.DescriptionEn = req.DescriptionEn; c.DescriptionAr = req.DescriptionAr; c.ImageUrl = req.ImageUrl; c.IsActive = req.IsActive;
        _uow.Categories.Update(c); await _uow.SaveChangesAsync();
        return ApiResponse<CategoryResponse>.Ok(Map(c), "Updated.");
    }

    public async Task<ApiResponse<bool>> DeleteAsync(int id)
    {
        var c = await _uow.Categories.GetByIdAsync(id);
        if (c == null) return ApiResponse<bool>.Fail("Not found.");
        _uow.Categories.Remove(c); await _uow.SaveChangesAsync();
        return ApiResponse<bool>.Ok(true, "Deleted.");
    }

    private static CategoryResponse Map(Category c) => new() { Id = c.Id, NameEn = c.NameEn, NameAr = c.NameAr, DescriptionEn = c.DescriptionEn, DescriptionAr = c.DescriptionAr, ImageUrl = c.ImageUrl, IsActive = c.IsActive, ProductCount = c.Products?.Count ?? 0 };
}
