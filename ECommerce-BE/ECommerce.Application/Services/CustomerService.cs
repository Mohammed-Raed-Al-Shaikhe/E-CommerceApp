using ECommerce.Application.Interfaces;
using ECommerce.Application.Interfaces.Repositories;
using ECommerce.Domain.DTOs.Requests.Profile;
using ECommerce.Domain.DTOs.Responses;
using ECommerce.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Application.Services;

public class CustomerService : ICustomerService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IUnitOfWork _uow;
    public CustomerService(UserManager<ApplicationUser> userManager, IUnitOfWork uow) { _userManager = userManager; _uow = uow; }

    public async Task<ApiResponse<List<CustomerResponse>>> GetAllAsync()
    {
        var customers = await _userManager.GetUsersInRoleAsync("Customer");
        return ApiResponse<List<CustomerResponse>>.Ok(customers.Select(MapCustomer).ToList());
    }

    public async Task<ApiResponse<CustomerResponse>> GetByIdAsync(string id)
    {
        var user = await _userManager.Users.Include(u => u.Addresses).Include(u => u.Orders).FirstOrDefaultAsync(u => u.Id == id);
        return user == null ? ApiResponse<CustomerResponse>.Fail("Not found.") : ApiResponse<CustomerResponse>.Ok(MapCustomer(user));
    }

    public async Task<ApiResponse<bool>> BanAsync(string id) { var u = await _userManager.FindByIdAsync(id); if (u == null) return ApiResponse<bool>.Fail("Not found."); u.IsBanned = true; await _userManager.UpdateAsync(u); return ApiResponse<bool>.Ok(true, "Banned."); }
    public async Task<ApiResponse<bool>> ActivateAsync(string id) { var u = await _userManager.FindByIdAsync(id); if (u == null) return ApiResponse<bool>.Fail("Not found."); u.IsBanned = false; await _userManager.UpdateAsync(u); return ApiResponse<bool>.Ok(true, "Activated."); }

    public async Task<ApiResponse<CustomerResponse>> UpdateProfileAsync(string userId, UpdateProfileRequest request)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user == null) return ApiResponse<CustomerResponse>.Fail("Not found.");
        user.FirstName = request.FirstName; user.LastName = request.LastName; user.PhoneNumber = request.PhoneNumber;
        await _userManager.UpdateAsync(user);
        return ApiResponse<CustomerResponse>.Ok(MapCustomer(user), "Profile updated.");
    }

    public async Task<ApiResponse<AddressResponse>> AddAddressAsync(string userId, AddAddressRequest request)
    {
        if (request.IsDefault)
        {
            var existing = await _uow.CustomerAddresses.FindAsync(a => a.UserId == userId && a.IsDefault);
            foreach (var a in existing) { a.IsDefault = false; _uow.CustomerAddresses.Update(a); }
        }
        var address = new CustomerAddress { UserId = userId, City = request.City, Street = request.Street, BuildingNumber = request.BuildingNumber, IsDefault = request.IsDefault };
        await _uow.CustomerAddresses.AddAsync(address); await _uow.SaveChangesAsync();
        return ApiResponse<AddressResponse>.Ok(new AddressResponse { Id = address.Id, City = address.City, Street = address.Street, BuildingNumber = address.BuildingNumber, IsDefault = address.IsDefault }, "Address added.");
    }

    public async Task<ApiResponse<bool>> DeleteAddressAsync(string userId, int addressId)
    {
        var address = await _uow.CustomerAddresses.FirstOrDefaultAsync(a => a.Id == addressId && a.UserId == userId);
        if (address == null) return ApiResponse<bool>.Fail("Not found.");
        _uow.CustomerAddresses.Remove(address); await _uow.SaveChangesAsync();
        return ApiResponse<bool>.Ok(true, "Deleted.");
    }

    private static CustomerResponse MapCustomer(ApplicationUser u) => new()
    {
        Id = u.Id, FullName = $"{u.FirstName} {u.LastName}", Email = u.Email ?? "", PhoneNumber = u.PhoneNumber ?? "",
        IsBanned = u.IsBanned, LastLoginAt = u.LastLoginAt,
        LastOrderDate = u.Orders?.MaxBy(o => o.OrderDate)?.OrderDate, TotalOrders = u.Orders?.Count ?? 0,
        Addresses = u.Addresses?.Select(a => new AddressResponse { Id = a.Id, City = a.City, Street = a.Street, BuildingNumber = a.BuildingNumber, IsDefault = a.IsDefault }).ToList() ?? []
    };
}
