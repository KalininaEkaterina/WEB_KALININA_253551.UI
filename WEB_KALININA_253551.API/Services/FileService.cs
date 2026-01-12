using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;

namespace WEB_KALININA_253551.API.Services
{
    public class FileService : IFileService
    {
        private readonly string _imagesPath;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public FileService(IWebHostEnvironment env, IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
            _imagesPath = Path.Combine(env.WebRootPath, "Images");

            if (!Directory.Exists(_imagesPath))
            {
                Directory.CreateDirectory(_imagesPath);
            }
        }

        public async Task<string> SaveFileAsync(IFormFile formFile)
        {
            if (formFile == null || formFile.Length == 0) return string.Empty;

            var fileName = Path.GetRandomFileName() + Path.GetExtension(formFile.FileName);
            var filePath = Path.Combine(_imagesPath, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await formFile.CopyToAsync(stream);
            }

            var request = _httpContextAccessor.HttpContext.Request;
            var fileUrl = $"{request.Scheme}://{request.Host}/Images/{fileName}";

            return fileUrl;
        }

        public Task DeleteFileAsync(string fileName)
        {
            var name = Path.GetFileName(fileName);
            var filePath = Path.Combine(_imagesPath, name);

            if (System.IO.File.Exists(filePath))
            {
                System.IO.File.Delete(filePath);
            }

            return Task.CompletedTask;
        }
    }
}