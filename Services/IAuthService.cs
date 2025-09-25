
// Services/IAuthService.cs
using Microsoft.AspNetCore.Identity.Data;
using TravelPackageBooking.Models;
using TravelPackageBooking.DTOs;
namespace TravelPackageBooking.Services
{
// Services/IAuthService.cs

public interface IAuthService
    {
        Task<User> RegisterCustomerAsync(DTOs.RegisterRequestDto request);
        Task<string?> LoginAsync(DTOs.LoginRequestDto request);
        Task<bool> UpdateUserRoleAsync(int userId, Role newRole);
        
    }
}