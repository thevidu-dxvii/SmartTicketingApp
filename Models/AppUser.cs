using System.ComponentModel.DataAnnotations;

namespace SmartTicketingApp.Models
{
    public class AppUser
    {
        [Key]
        public int UserID { get; set; }

        [Required]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;
        
        public string Role { get; set; } = "Member"; 

        public ICollection<Booking> Bookings { get; set; }
        public ICollection<Review> Reviews { get; set; }
    }
}