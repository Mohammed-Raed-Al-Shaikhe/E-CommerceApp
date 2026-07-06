using System.Security.Claims;
using ECommerce.Application.Interfaces;
using ECommerce.Domain.DTOs.Requests.Product;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace ECommerce.API.Controllers;
[ApiController, Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly IProductService _svc;
    public ProductsController(IProductService svc) => _svc = svc;
    private string? UserId => User.FindFirstValue(ClaimTypes.NameIdentifier);
    [HttpGet] public async Task<IActionResult> GetAll([FromQuery] int? categoryId, [FromQuery] int? brandId, [FromQuery] bool? isAvailable) => Ok(await _svc.GetAllAsync(categoryId, brandId, isAvailable, UserId));
    [HttpGet("{id}")] public async Task<IActionResult> GetById(int id) => Ok(await _svc.GetByIdAsync(id, UserId));
    [HttpGet("search")] public async Task<IActionResult> Search([FromQuery] string keyword) => Ok(await _svc.SearchAsync(keyword, UserId));
    [HttpGet("{id}/related")] public async Task<IActionResult> GetRelated(int id) => Ok(await _svc.GetRelatedAsync(id, UserId));
    [HttpGet("category/{categoryId}")] public async Task<IActionResult> GetByCategory(int categoryId) => Ok(await _svc.GetByCategoryAsync(categoryId, UserId));
    [HttpGet("{id}/reviews")] public async Task<IActionResult> GetReviews(int id) => Ok(await _svc.GetReviewsAsync(id));
    [HttpPost, Authorize(Roles = "Admin")] public async Task<IActionResult> Create([FromBody] CreateProductRequest req) => Ok(await _svc.CreateAsync(req, User.FindFirstValue(ClaimTypes.Email)!));
    [HttpPut("{id}"), Authorize(Roles = "Admin")] public async Task<IActionResult> Update(int id, [FromBody] UpdateProductRequest req) => Ok(await _svc.UpdateAsync(id, req, User.FindFirstValue(ClaimTypes.Email)!));
    [HttpDelete("{id}"), Authorize(Roles = "Admin")] public async Task<IActionResult> Delete(int id) => Ok(await _svc.DeleteAsync(id));
}
