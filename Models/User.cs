using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
// Models/User.cs
namespace TravelPackageBooking.Models
{

    public class User
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int UserId { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; } // Used for login

        [Required]
        public string PasswordHash { get; set; } // Stores the securely hashed password

        [Required]
        public Role Role { get; set; }

        public string? ContactNumber { get; set; }
    }
}