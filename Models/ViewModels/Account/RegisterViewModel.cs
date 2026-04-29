using System.ComponentModel.DataAnnotations;

namespace QLPhongTro.Models.ViewModels.Account
{
    public class RegisterViewModel
    {
        [Required]
        public string Username { get; set; }

        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        [Required]
        [Compare("Password", ErrorMessage = "Mật khẩu nhập lại không khớp")]
        public string ConfirmPassword { get; set; }

        [Required]
        public string FullName { get; set; }
        public string PhoneNumber { get; set; }

        [Required]
        public string Role { get; set; } = "User"; // User hoặc Landlord
    }
}