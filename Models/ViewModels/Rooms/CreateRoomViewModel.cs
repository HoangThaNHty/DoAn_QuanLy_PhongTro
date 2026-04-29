using System.ComponentModel.DataAnnotations;

namespace QLPhongTro.Models.ViewModels.Rooms
{
    public class CreateRoomViewModel
    {
        [Required(ErrorMessage = "Vui lòng nhập tiêu đề bài đăng")]
        [Display(Name = "Tiêu đề")]
        public string Title { get; set; } = null!;

        [Required(ErrorMessage = "Vui lòng nhập địa chỉ")]
        [Display(Name = "Địa chỉ")]
        public string Address { get; set; } = null!;

        [Required(ErrorMessage = "Vui lòng chọn Quận/Huyện")]
        [Display(Name = "Quận/Huyện")]
        public string District { get; set; } = null!;

        public string? DistrictName { get; set; }
        public double Latitude { get; set; }
        public double Longitude { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập diện tích")]
        [Range(1, 1000, ErrorMessage = "Diện tích phải lớn hơn 0")]
        [Display(Name = "Diện tích (m2)")]
        public decimal? Area { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập giá phòng")]
        [Range(0, double.MaxValue, ErrorMessage = "Giá phòng không hợp lệ")]
        [Display(Name = "Giá thuê (VNĐ)")]
        public decimal BasePrice { get; set; }

        [Display(Name = "Mô tả chi tiết")]
        public string? Description { get; set; }

        [Display(Name = "Hình ảnh")]
        [MaxFileSize(10 * 1024 * 1024)] // Tối đa 10MB mỗi file
        [AllowedExtensions(new string[] { ".jpg", ".jpeg", ".png", ".gif", ".webp" })]
        public List<IFormFile>? Images { get; set; }
    }

    // --- Custom Validation Attributes ---

    public class MaxFileSizeAttribute : ValidationAttribute
    {
        private readonly int _maxFileSize;
        public MaxFileSizeAttribute(int maxFileSize)
        {
            _maxFileSize = maxFileSize;
        }

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            var files = value as List<IFormFile>;
            if (files != null)
            {
                foreach (var file in files)
                {
                    if (file.Length > _maxFileSize)
                    {
                        return new ValidationResult($"File {file.FileName} quá lớn. Tối đa {_maxFileSize / 1024 / 1024}MB.");
                    }
                }
            }
            return ValidationResult.Success;
        }
    }

    public class AllowedExtensionsAttribute : ValidationAttribute
    {
        private readonly string[] _extensions;
        public AllowedExtensionsAttribute(string[] extensions)
        {
            _extensions = extensions;
        }

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            var files = value as List<IFormFile>;
            if (files != null)
            {
                foreach (var file in files)
                {
                    var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
                    if (!_extensions.Contains(extension))
                    {
                        return new ValidationResult($"File {file.FileName} không hợp lệ. Chỉ chấp nhận: {string.Join(", ", _extensions)}");
                    }
                }
            }
            return ValidationResult.Success;
        }
    }
}