using System.Security.Claims;
using ECommerce.Application.Interfaces;
using ECommerce.Domain.DTOs.Requests.Order;
using ECommerce.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace ECommerce.API.Controllers;
[ApiController, Route("api/[controller]"), Authorize]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _svc;
    public OrdersController(IOrderService svc) => _svc = svc;
    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;
    [HttpGet, Authorize(Roles = "Admin")] public async Task<IActionResult> GetAll() => Ok(await _svc.GetAllAsync());
    [HttpGet("{id}")] public async Task<IActionResult> GetById(int id) => Ok(await _svc.GetByIdAsync(id));
    [HttpGet("my-orders")] public async Task<IActionResult> GetMyOrders() => Ok(await _svc.GetByCustomerAsync(UserId));
    [HttpPost] public async Task<IActionResult> Create([FromBody] CreateOrderRequest req) => Ok(await _svc.CreateAsync(req, UserId));
    [HttpPatch("{id}/status"), Authorize(Roles = "Admin")] public async Task<IActionResult> UpdateStatus(int id, [FromBody] OrderStatus status) => Ok(await _svc.UpdateStatusAsync(id, status));
    [HttpDelete("{orderId}/items/{productId}"), Authorize(Roles = "Admin")] public async Task<IActionResult> RemoveItem(int orderId, int productId) => Ok(await _svc.RemoveItemAsync(orderId, productId));
    [HttpPost("{id}/cancel"), Authorize(Roles = "Admin")] public async Task<IActionResult> Cancel(int id) => Ok(await _svc.CancelAsync(id));
    [HttpPost("review")] public async Task<IActionResult> AddReview([FromBody] AddReviewRequest req) => Ok(await _svc.AddReviewAsync(req, UserId));
}
