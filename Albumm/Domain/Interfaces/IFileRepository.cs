using Microsoft.AspNetCore.Http;

namespace Albumm.Domain.Interfaces
{
    public interface IFileRepository
    {
        Task<string?> SaveFileAsync(IFormFile file, string user = "Admin");
    }
}