using System.ComponentModel.DataAnnotations;

namespace SmartTicketingApp.Models
{
    public class Inquiry
    {
        public int InquiryID {get; set;}

        [Required]
        [EmailAddress]
        public string? GuestEmail {get; set;}

        [Required]
        [StringLength(500)]
        public string? Message {get; set;}

        public DateTime InquiryDate {get; set;} = DateTime.Now;

        public int EventID {get; set;}
        public Event? Event {get; set;}
    }
}