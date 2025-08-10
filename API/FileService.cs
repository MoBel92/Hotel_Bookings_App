using Microsoft.AspNetCore.Hosting;

namespace StartMyNewApp.Services
{
    public class FileService : IFileService
    {
        private readonly IWebHostEnvironment _env;

        public FileService(IWebHostEnvironment env)
        {
            _env = env;
        }

        public async Task<string> SaveAsync(IFormFile file, string subfolder = "uploads")
        {
            if (file == null || file.Length == 0) throw new ArgumentException("Empty file");

            var root = Path.Combine(_env.WebRootPath ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot"),
                                    subfolder);
            Directory.CreateDirectory(root);

            var fname = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
            var fullPath = Path.Combine(root, fname);

            using (var stream = new FileStream(fullPath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            // return a web-friendly relative path, e.g. /uploads/abc.jpg
            var relPath = $"/{subfolder}/{fname}".Replace("\\", "/");
            return relPath;
        }

        public Task<bool> DeleteAsync(string relativePath)
        {
            if (string.IsNullOrWhiteSpace(relativePath)) return Task.FromResult(false);

            var trimmed = relativePath.TrimStart('/', '\\');
            var fullPath = Path.Combine(_env.WebRootPath ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot"),
                                        trimmed.Replace("/", Path.DirectorySeparatorChar.ToString()));

            if (File.Exists(fullPath))
            {
                File.Delete(fullPath);
                return Task.FromResult(true);
            }
            return Task.FromResult(false);
        }
    }
}
