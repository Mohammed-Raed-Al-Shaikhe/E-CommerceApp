using System.Security.Claims;
using ECommerce.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace ECommerce.API.Controllers;
[ApiController, Route("api/[controller]"), Authorize]
public class WishlistController : ControllerBase
{
    private readonly IWishlistService _svc;
    public WishlistController(IWishlistService svc) => _svc = svc;
    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;
    [HttpGet] public async Task<IActionResult> Get() => Ok(await _svc.GetAsync(UserId));
    [HttpPost("{productId}")] public async Task<IActionResult> Add(int productId) => Ok(await _svc.AddAsync(UserId, productId));
    [HttpDelete("{productId}")] public async Task<IActionResult> Remove(int productId) => Ok(await _svc.RemoveAsync(UserId, productId));
    [HttpPost("{productId}/toggle")] public async Task<IActionResult> Toggle(int productId) => Ok(await _svc.ToggleAsync(UserId, productId));
}
