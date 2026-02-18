using System.ComponentModel.DataAnnotations;

namespace SmartTicketingApp.Models
{
    public class Booking
    {
        [Key]
        public int BookingID { get; set; }

        public DateTime BookingDate { get; set; } = DateTime.Now;

        [Required]
        public int SeatCount { get; set; }

        public string SeatType {get; set;} = "Standard";

        public int UserID { get; set; }
        public AppUser? User { get; set; } 

        public int EventID { get; set; }
        public Event? Event { get; set; }
    }
}