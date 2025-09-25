// Services/AuthService.cs

using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using TravelPackageBooking.Data;
using TravelPackageBooking.DTOs;
using TravelPackageBooking.Models;
using TravelPackageBooking.Services;

public class AuthService : IAuthService
{
    private readonly ApplicationDbContext _context;
    private readonly IConfiguration _configuration;
    

    public AuthService(ApplicationDbContext context, IConfiguration configuration)
    {
        _context = context;
        _configuration = configuration;
        
    }

    public async Task<User> RegisterCustomerAsync(RegisterRequestDto request)
    {
        // Check if user already exists
        if (await _context.Users.AnyAsync(u => u.Email == request.Email))
        {
            throw new InvalidOperationException("User with this email already exists.");
        }

        var user = new User
        {
            Name = request.Name,
            Email = request.Email,
            Role = Role.Customer, // Default role for new registrations
            ContactNumber = request.ContactNumber,
        };

        //[cite_start]// Hash the password securely [cite: 9, 104]
        user.PasswordHash = new PasswordHasher<User>().HashPassword(user, request.Password);


        _context.Users.Add(user);
        await _context.SaveChangesAsync();
        return user;
    }

    public async Task<string?> LoginAsync(LoginRequestDto request)
    {
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == request.Email);
        if (user == null) return null;

        //[cite_start]// Verify the provided password against the stored hash [cite: 9]
        

        if (new PasswordHasher<User>().VerifyHashedPassword(user,user.PasswordHash,request.Password)==PasswordVerificationResult.Success)
        {
           // [cite_start]// Generate the JWT Token [cite: 33, 104]
            return GenerateJwtToken(user);
        }

        return null;
    }

    //[cite_start]// Feature: Admins manage travel agent accounts [cite: 38]
    public async Task<bool> UpdateUserRoleAsync(int userId, Role newRole)
    {
        var user = await _context.Users.FindAsync(userId);
        if (user == null) return false;

        user.Role = newRole;
        await _context.SaveChangesAsync();
        return true;
    }

    private string GenerateJwtToken(User user)
    {
      //  [cite_start]// Claims include user details and their assigned role [cite: 8, 34]
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim(ClaimTypes.Role, user.Role.ToString())
        };

        // Configuration setup
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _configuration["Jwt:Issuer"],
            audience: _configuration["Jwt:Audience"],
            claims: claims,
            expires: DateTime.Now.AddMinutes(30),
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    
}