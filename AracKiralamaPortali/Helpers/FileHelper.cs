namespace AracKiralamaPortali.Helpers
{
    // Araç fotoğrafını wwwroot/uploads/cars klasörüne kaydeder ve tarayıcı adresini döner.
    public static class FileHelper
    {
        private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png", ".webp" };
        public const long MaxSize = 2 * 1024 * 1024; // 2 MB

        public static string Validate(IFormFile file)
        {
            if (file == null || file.Length == 0) return null;
            var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!AllowedExtensions.Contains(ext)) return "Sadece .jpg, .jpeg, .png veya .webp dosyası yükleyebilirsiniz!";
            if (file.Length > MaxSize) return "Fotoğraf en fazla 2 MB olabilir!";
            return null;
        }

        public static async Task<string> SaveCarImageAsync(IFormFile file, string webRootPath)
        {
            var folder = Path.Combine(webRootPath, "uploads", "cars");
            Directory.CreateDirectory(folder);

            // Aynı isimli dosyalar çakışmasın diye benzersiz (Guid) isim veriyoruz
            var fileName = Guid.NewGuid().ToString("N") + Path.GetExtension(file.FileName).ToLowerInvariant();
            using (var stream = new FileStream(Path.Combine(folder, fileName), FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }
            return "/uploads/cars/" + fileName;
        }

        public static void DeleteCarImage(string url, string webRootPath)
        {
            if (string.IsNullOrEmpty(url) || !url.StartsWith("/uploads/cars/")) return;
            var path = Path.Combine(webRootPath, url.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));
            if (File.Exists(path)) File.Delete(path);
        }
    }
}
