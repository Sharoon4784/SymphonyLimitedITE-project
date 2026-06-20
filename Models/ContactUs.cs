using System.ComponentModel.DataAnnotations;

namespace SymphonyLimitedE_project.Models
{
    public class ContactUs
    {
        [Key]
        public int ContactID { get; set; }

        [Required]
        public string BranchName { get; set; }

        [Required]
        public string Address { get; set; }

        [Required]
        public string PhoneNumber { get; set; }

        public string Email { get; set; }
    }
}
