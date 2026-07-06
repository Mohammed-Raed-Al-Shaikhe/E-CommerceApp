using System.Security.Claims;
using ECommerce.Application.Interfaces;
using ECommerce.Domain.DTOs.Requests.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace ECommerce.API.Controllers;
[ApiController, Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _svc;
    public AuthController(IAuthService svc) => _svc = svc;
    [HttpPost("register")] public async Task<IActionResult> Register([FromBody] RegisterRequest req) => Ok(await _svc.RegisterAsync(req));
    [HttpPost("login")] public async Task<IActionResult> Login([FromBody] LoginRequest req) => Ok(await _svc.LoginAsync(req));
    [HttpGet("verify-email")] public async Task<IActionResult> VerifyEmail([FromQuery] string userId, [FromQuery] string token) => Ok(await _svc.VerifyEmailAsync(userId, token));
    [HttpPost("forgot-password")] public async Task<IActionResult> ForgotPassword([FromBody] string email) => Ok(await _svc.ForgotPasswordAsync(email));
    [HttpPost("reset-password")] public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordRequest req) => Ok(await _svc.ResetPasswordAsync(req));
    [HttpPost("change-password"), Authorize] public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordRequest req) => Ok(await _svc.ChangePasswordAsync(User.FindFirstValue(ClaimTypes.NameIdentifier)!, req));
}
