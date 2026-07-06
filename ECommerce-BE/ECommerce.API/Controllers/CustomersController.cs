using System.Security.Claims;
using ECommerce.Application.Interfaces;
using ECommerce.Domain.DTOs.Requests.Profile;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace ECommerce.API.Controllers;
[ApiController, Route("api/[controller]")]
public class CustomersController : ControllerBase
{
    private readonly ICustomerService _svc;
    public CustomersController(ICustomerService svc) => _svc = svc;
    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;
    [HttpGet, Authorize(Roles = "Admin")] public async Task<IActionResult> GetAll() => Ok(await _svc.GetAllAsync());
    [HttpGet("{id}"), Authorize(Roles = "Admin")] public async Task<IActionResult> GetById(string id) => Ok(await _svc.GetByIdAsync(id));
    [HttpPost("{id}/ban"), Authorize(Roles = "Admin")] public async Task<IActionResult> Ban(string id) => Ok(await _svc.BanAsync(id));
    [HttpPost("{id}/activate"), Authorize(Roles = "Admin")] public async Task<IActionResult> Activate(string id) => Ok(await _svc.ActivateAsync(id));
    [HttpPut("profile"), Authorize] public async Task<IActionResult> UpdateProfile([FromBody] UpdateProfileRequest req) => Ok(await _svc.UpdateProfileAsync(UserId, req));
    [HttpPost("addresses"), Authorize] public async Task<IActionResult> AddAddress([FromBody] AddAddressRequest req) => Ok(await _svc.AddAddressAsync(UserId, req));
    [HttpDelete("addresses/{addressId}"), Authorize] public async Task<IActionResult> DeleteAddress(int addressId) => Ok(await _svc.DeleteAddressAsync(UserId, addressId));
}
