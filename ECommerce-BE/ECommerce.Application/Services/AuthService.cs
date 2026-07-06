using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using ECommerce.Application.Interfaces;
using ECommerce.Domain.DTOs.Requests.Auth;
using ECommerce.Domain.DTOs.Responses;
using ECommerce.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace ECommerce.Application.Services;

public class AuthService : IAuthService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IConfiguration _config;

    public AuthService(UserManager<ApplicationUser> userManager, IConfiguration config)
    { _userManager = userManager; _config = config; }

    public async Task<ApiResponse<AuthResponse>> RegisterAsync(RegisterRequest request)
    {
        if (await _userManager.FindByEmailAsync(request.Email) != null)
            return ApiResponse<AuthResponse>.Fail("Email already in use.");

        var user = new ApplicationUser { FirstName = request.FirstName, LastName = request.LastName, Email = request.Email, UserName = request.Email, PhoneNumber = request.PhoneNumber };
        var result = await _userManager.CreateAsync(user, request.Password);
        if (!result.Succeeded) return ApiResponse<AuthResponse>.Fail("Registration failed.", result.Errors.Select(e => e.Description).ToList());

        await _userManager.AddToRoleAsync(user, "Customer");
        // TODO: Send email verification
        return ApiResponse<AuthResponse>.Ok(await BuildAuthResponseAsync(user), "Registration successful.");
    }

    public async Task<ApiResponse<AuthResponse>> LoginAsync(LoginRequest request)
    {
        var user = await _userManager.FindByEmailAsync(request.Email);
        if (user == null || !await _userManager.CheckPasswordAsync(user, request.Password))
            return ApiResponse<AuthResponse>.Fail("Invalid email or password.");
        if (user.IsBanned) return ApiResponse<AuthResponse>.Fail("Your account has been banned.");
        user.LastLoginAt = DateTime.UtcNow;
        await _userManager.UpdateAsync(user);
        return ApiResponse<AuthResponse>.Ok(await BuildAuthResponseAsync(user));
    }

    public async Task<ApiResponse<bool>> VerifyEmailAsync(string userId, string token)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user == null) return ApiResponse<bool>.Fail("User not found.");
        var result = await _userManager.ConfirmEmailAsync(user, token);
        return result.Succeeded ? ApiResponse<bool>.Ok(true, "Email verified.") : ApiResponse<bool>.Fail("Invalid token.");
    }

    public async Task<ApiResponse<bool>> ForgotPasswordAsync(string email)
    {
        var user = await _userManager.FindByEmailAsync(email);
        if (user == null) return ApiResponse<bool>.Ok(true, "If account exists, reset email sent.");
        var token = await _userManager.GeneratePasswordResetTokenAsync(user);
        // TODO: Send reset email
        return ApiResponse<bool>.Ok(true, "Password reset email sent.");
    }

    public async Task<ApiResponse<bool>> ResetPasswordAsync(ResetPasswordRequest request)
    {
        var user = await _userManager.FindByEmailAsync(request.Email);
        if (user == null) return ApiResponse<bool>.Fail("User not found.");
        var result = await _userManager.ResetPasswordAsync(user, request.Token, request.NewPassword);
        return result.Succeeded ? ApiResponse<bool>.Ok(true) : ApiResponse<bool>.Fail("Reset failed.", result.Errors.Select(e => e.Description).ToList());
    }

    public async Task<ApiResponse<bool>> ChangePasswordAsync(string userId, ChangePasswordRequest request)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user == null) return ApiResponse<bool>.Fail("User not found.");
        var result = await _userManager.ChangePasswordAsync(user, request.CurrentPassword, request.NewPassword);
        return result.Succeeded ? ApiResponse<bool>.Ok(true, "Password changed.") : ApiResponse<bool>.Fail("Failed.", result.Errors.Select(e => e.Description).ToList());
    }

    private async Task<AuthResponse> BuildAuthResponseAsync(ApplicationUser user)
    {
        var roles = await _userManager.GetRolesAsync(user);
        var claims = new List<Claim> { new(ClaimTypes.NameIdentifier, user.Id), new(ClaimTypes.Email, user.Email!), new(ClaimTypes.Name, $"{user.FirstName} {user.LastName}") };
        claims.AddRange(roles.Select(r => new Claim(ClaimTypes.Role, r)));
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));
        var expires = DateTime.UtcNow.AddDays(7);
        var token = new JwtSecurityToken(issuer: _config["Jwt:Issuer"], audience: _config["Jwt:Audience"], claims: claims, expires: expires, signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256));
        return new AuthResponse { Token = new JwtSecurityTokenHandler().WriteToken(token), ExpiresAt = expires, UserId = user.Id, Email = user.Email!, FullName = $"{user.FirstName} {user.LastName}", Roles = roles.ToList() };
    }
}
