using System.ComponentModel.DataAnnotations;

namespace SmartTicketingApp.Models
{
    public class Review
    {
        [Key]
        public int ReviewID { get; set; }

        [Required]
        [Range(1, 5)]
        public int Rating { get; set; }

        [Required]
        [StringLength(200)]
        public string Comments { get; set; } = string.Empty;

        public DateTime DatePosted {get; set;} = DateTime.Now;
        
        public int UserID { get; set; }
        public AppUser? User { get; set; }

        public int EventID { get; set; }
        public Event? Event { get; set; }
    }
}