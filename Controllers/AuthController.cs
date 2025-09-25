// Controllers/AuthController.cs

using Microsoft.AspNetCore.Mvc;
using TravelPackageBooking.Services;

using Microsoft.AspNetCore.Identity.Data;
using TravelPackageBooking.DTOs;
using Microsoft.AspNetCore.Authorization;

[Route("api/[controller]")]
[ApiController]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    // POST /api/auth/register/customer
    [HttpPost("register/customer")]
    public async Task<IActionResult> RegisterCustomer([FromBody] RegisterRequestDto request)
    {
        try
        {
            var user = await _authService.RegisterCustomerAsync(request);
            return CreatedAtAction(nameof(RegisterCustomer), new { id = user.UserId },
                new { message = "Customer registered successfully." });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    // POST /api/auth/login
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequestDto request)
    {
        //[cite_start]// User authentication and JWT token generation [cite: 9, 33, 104]
        var token = await _authService.LoginAsync(request);

        if (token == null)
        {
            return Unauthorized(new { message = "Invalid email or password." });
        }

        return Ok(new { token = token, message = "Login successful." });
    }
    [HttpGet("protected")]
    [Authorize]
    public ActionResult get()
    {
        return Ok("you are signed in");
    }
}