using QLPhongTro.Models.ViewModels.Account;
using System.Text.RegularExpressions;

namespace QLPhongTro.Validators
{
    public static class UserValidator
    {
        public static Dictionary<string, string> ValidateRegister(RegisterViewModel model)
        {
            var errors = new Dictionary<string, string>();

            if (model.Username.Length < 4)
                errors.Add("Username", "Tên đăng nhập phải ít nhất 4 ký tự.");

            if (!Regex.IsMatch(model.PhoneNumber, @"^\d{10,11}$"))
                errors.Add("PhoneNumber", "Số điện thoại không hợp lệ.");

            if (model.Password.Length < 6)
                errors.Add("Password", "Mật khẩu phải có ít nhất 6 ký tự.");

            return errors;
        }
    }
}