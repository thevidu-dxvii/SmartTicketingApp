using System.ComponentModel.DataAnnotations;

namespace SmartTicketingApp.Models
{
    public class Review
    {
        [Key]
        public int ReviewID { get; set; }

        [Range(1, 5)]
        public int Rating { get; set; }

        public string Comments { get; set; } = string.Empty;

        public int UserID { get; set; }
        public AppUser? User { get; set; }

        public int EventID { get; set; }
        public Event? Event { get; set; }
    }
}