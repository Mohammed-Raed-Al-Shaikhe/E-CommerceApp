using ECommerce.Application.Interfaces;
using ECommerce.Domain.DTOs.Requests.Category;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace ECommerce.API.Controllers;
[ApiController, Route("api/[controller]")]
public class CategoriesController : ControllerBase
{
    private readonly ICategoryService _svc;
    public CategoriesController(ICategoryService svc) => _svc = svc;
    [HttpGet] public async Task<IActionResult> GetAll([FromQuery] bool? isActive) => Ok(await _svc.GetAllAsync(isActive));
    [HttpGet("{id}")] public async Task<IActionResult> GetById(int id) => Ok(await _svc.GetByIdAsync(id));
    [HttpPost, Authorize(Roles = "Admin")] public async Task<IActionResult> Create([FromBody] CreateCategoryRequest req) => Ok(await _svc.CreateAsync(req));
    [HttpPut("{id}"), Authorize(Roles = "Admin")] public async Task<IActionResult> Update(int id, [FromBody] UpdateCategoryRequest req) => Ok(await _svc.UpdateAsync(id, req));
    [HttpDelete("{id}"), Authorize(Roles = "Admin")] public async Task<IActionResult> Delete(int id) => Ok(await _svc.DeleteAsync(id));
}
