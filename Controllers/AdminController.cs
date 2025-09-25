// Controllers/AdminController.cs

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TravelPackageBooking.Models;
using TravelPackageBooking.Services;

[Route("api/[controller]")]
[ApiController]
//[cite_start]// Enforce access control: only users with the 'Admin' role can access these endpoints [cite: 8, 34]
[Authorize(Roles = "Admin")]
public class AdminController : ControllerBase
{
    private readonly IAuthService _authService;

    public AdminController(IAuthService authService)
    {
        _authService = authService;
    }

    // PUT /api/admin/user/{userId}/role?role=TravelAgent
    //[cite_start]// Allows Admins to manage travel agent accounts [cite: 38]
    [HttpPut("user/{userId}/role")]
    public async Task<IActionResult> UpdateRole(int userId, [FromQuery] string role)
    {
        if (!Enum.TryParse(role, true, out Role newRole) || newRole == Role.Admin)
        {
            return BadRequest("Invalid role specified for update.");
        }

        var success = await _authService.UpdateUserRoleAsync(userId, newRole);

        if (success)
        {
            return Ok($"User {userId}'s role updated to {newRole}.");
        }

        return NotFound($"User with ID {userId} not found.");
    }
}