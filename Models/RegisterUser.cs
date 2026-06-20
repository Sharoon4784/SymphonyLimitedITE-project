using System.ComponentModel.DataAnnotations;

namespace SymphonyLimitedE_project.Models
{
    public class RegisterUser
    {
        [Key]
        public int UserID { get; set; }
        [Required]
        public string UserName { get; set; }
        [EmailAddress]
        public string UserEmail { get; set; }
        [Required]
        public string UserAddress { get; set; }
        [Required]
        public string UserPassword { get; set; }

        public string UserRole { get; set; }
        public string? EmailOTP { get; set; }

        public DateTime? OTPExpiry { get; set; }

        public bool IsEmailVerified { get; set; }

        public string? ResetPasswordOTP { get; set; }

        public DateTime? ResetPasswordOTPExpiry { get; set; }
    }
}
