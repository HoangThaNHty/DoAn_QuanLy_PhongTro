namespace QLPhongTro.Helpers
{
    public static class FileHelper
    {
        public static async Task<string> UploadFileAsync(IFormFile file, string webRootPath)
        {
            // Kiểm tra đuôi file hợp lệ (Whitelist)
            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
            var fileExtension = Path.GetExtension(file.FileName).ToLowerInvariant();

            if (!allowedExtensions.Contains(fileExtension))
            {
                throw new Exception("Định dạng file không hợp lệ! Chỉ chấp nhận file ảnh (jpg, png, gif, webp).");
            }

            //  Tạo đường dẫn lưu file
            var folder = Path.Combine(webRootPath, "images", "rooms");
            if (!Directory.Exists(folder))
            {
                Directory.CreateDirectory(folder);
            }

            //  Tạo tên file ngẫu nhiên để tránh trùng lặp
            var fileName = Guid.NewGuid().ToString() + fileExtension;
            var filePath = Path.Combine(folder, fileName);

            // Lưu file
            using var fs = new FileStream(filePath, FileMode.Create);
            await file.CopyToAsync(fs);

            // Trả về đường dẫn tương đối
            return "/images/rooms/" + fileName;
        }
    }
}