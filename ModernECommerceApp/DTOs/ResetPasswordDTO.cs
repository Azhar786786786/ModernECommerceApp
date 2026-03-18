using System.ComponentModel.DataAnnotations;

namespace ModernECommerceApp.DTOs
{
    public class ResetPasswordDTO
    {
        [Required]
        public string UserId { get; set; }
        [Required]
        public string Token { get; set; }
        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; }
        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "The Password and Confirmation Password do not match!")]
        public string ConfirmPassword { get; set; }
    }
}
