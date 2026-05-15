using Albumm.Domain.Interfaces;
using Albumm.Infrastructure.Persistence;
using Microsoft.AspNetCore.Http;


namespace Albumm.Infrastructure.Adapters
{
    public class FileAdapter : IFileRepository
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;

        public FileAdapter(AppDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        public async Task<string?> SaveFileAsync(IFormFile uploadFile, string user = "Admin")
        {
            if (uploadFile == null || uploadFile.Length == 0) return null;

            string fileId = Guid.NewGuid().ToString();
            string extension = Path.GetExtension(uploadFile.FileName).ToLower();
            string fileName = fileId + extension;

            
            string folderPath = Path.Combine(_env.WebRootPath, "images", "covers");

            if (!Directory.Exists(folderPath)) Directory.CreateDirectory(folderPath);

            string fullPath = Path.Combine(folderPath, fileName);
            using (var stream = new FileStream(fullPath, FileMode.Create))
            {
                await uploadFile.CopyToAsync(stream);
            }

            var fileData = new Albumm.Domain.Entities.File
            {
                Id = fileId,
                FileName = uploadFile.FileName,
                FilePath = "/images/covers/" + fileName,
                CreateBy = user,
                CreateDate = DateTime.Now,
                UpdateBy = user,
                UpdateDate = DateTime.Now,
                IsDelete = false
            };

            _context.Files.Add(fileData);
            return fileId;
        }
    }
}