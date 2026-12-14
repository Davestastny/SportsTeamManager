using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using UTB.SportTeam.Application.Abstraction;

namespace UTB.SportTeam.Application.Implementation
{
    public class FileUploadService : IFileUploadService
    {
        private const long MaxFileSize = 2 * 1024 * 1024; // 2 MB
        private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png", ".webp" };

        private readonly IWebHostEnvironment environment;

        public FileUploadService(IWebHostEnvironment environment)
        {
            this.environment = environment;
        }

        public string? Validate(IFormFile file)
        {
            string extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!AllowedExtensions.Contains(extension))
            {
                return "Povolené jsou jen obrázky JPG, PNG nebo WEBP.";
            }
            if (file.Length > MaxFileSize)
            {
                return "Obrázek může mít maximálně 2 MB.";
            }
            return null;
        }

        public async Task<string> SaveImageAsync(IFormFile file, string folder)
        {
            string directory = Path.Combine(environment.WebRootPath, folder);
            Directory.CreateDirectory(directory);

            // nahodny nazev - aby se soubory neprepisovaly a nesel podstrcit vlastni nazev
            string fileName = Guid.NewGuid() + Path.GetExtension(file.FileName).ToLowerInvariant();
            string fullPath = Path.Combine(directory, fileName);

            using (FileStream stream = new FileStream(fullPath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            return "/" + folder.Replace('\\', '/') + "/" + fileName;
        }
    }
}
