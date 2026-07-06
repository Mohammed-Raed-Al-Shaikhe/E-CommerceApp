using ECommerce.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace ECommerce.API.Controllers;
[ApiController, Route("api/[controller]"), Authorize(Roles = "Admin")]
public class DashboardController : ControllerBase
{
    private readonly IDashboardService _svc;
    public DashboardController(IDashboardService svc) => _svc = svc;
    [HttpGet("sales")] public async Task<IActionResult> Sales() => Ok(await _svc.GetSalesDashboardAsync());
    [HttpGet("products")] public async Task<IActionResult> Products([FromQuery] int? productId) => Ok(await _svc.GetProductsDashboardAsync(productId));
}
