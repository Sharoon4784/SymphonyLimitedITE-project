using System.ComponentModel.DataAnnotations;

namespace SymphonyLimitedE_project.Models
{
    public class ContactMessage
    {
        [Key]
        public int MessageID { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        public string Email { get; set; }

        [Required]
        public string Subject { get; set; }

        [Required]
        public string Message { get; set; }
    }
}
