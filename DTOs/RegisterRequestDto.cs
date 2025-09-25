
// Models/RegisterRequest.cs

using System.ComponentModel.DataAnnotations;
namespace TravelPackageBooking.DTOs
{
    public class RegisterRequestDto
    {
        [Required] public string Name { get; set; }
        [Required][EmailAddress] public string Email { get; set; }
        [Required] public string Password { get; set; }
        public string ContactNumber { get; set; }
    }
}
