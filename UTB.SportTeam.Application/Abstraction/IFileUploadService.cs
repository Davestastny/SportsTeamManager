using Microsoft.AspNetCore.Http;

namespace UTB.SportTeam.Application.Abstraction
{
    public interface IFileUploadService
    {
        // vraci chybovou hlasku, nebo null kdyz je soubor v poradku
        string? Validate(IFormFile file);

        // ulozi obrazek do wwwroot/<folder> a vrati relativni cestu pro <img src>
        Task<string> SaveImageAsync(IFormFile file, string folder);
    }
}
