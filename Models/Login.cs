using System.ComponentModel.DataAnnotations;

namespace SymphonyLimitedE_project.Models
{
    public class Login
    {
        [Required]
        public string UserEmail { get; set; }

        [Required]
        public string UserPassword { get; set; }
    }
}
