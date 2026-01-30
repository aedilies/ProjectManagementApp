using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using ProjectManagementApp.BLL.Interfaces;
using ProjectManagementApp.DAL.Entities;
using System;
using System.IO;
using System.Threading.Tasks;

namespace ProjectManagementApp.BLL.Services
{
    /// Local file storage service implementation
    public class LocalFileStorageService : IFileStorageService
    {
        private readonly string _uploadPath;
        private readonly long _maxFileSize;
        private readonly string[] _allowedExtensions;

        public LocalFileStorageService(IWebHostEnvironment environment, IConfiguration configuration)
        {
            _uploadPath = Path.Combine(environment.ContentRootPath, "uploads");

            // Ensure upload directory exists
            if (!Directory.Exists(_uploadPath))
            {
                Directory.CreateDirectory(_uploadPath);
            }

            _maxFileSize = configuration.GetValue<long>("FileUpload:MaxFileSize", 10 * 1024 * 1024);
            _allowedExtensions = configuration.GetSection("FileUpload:AllowedExtensions").Get<string[]>()
                ?? new[] { ".pdf", ".doc", ".docx", ".xls", ".xlsx", ".txt", ".jpg", ".png", ".jpeg" };
        }

        public async Task<ProjectDocument> SaveFileAsync(IFormFile file)
        {
            // Validate file size
            if (file.Length > _maxFileSize)
            {
                throw new ArgumentException($"File size exceeds maximum allowed size of {_maxFileSize / (1024 * 1024)}MB");
            }

            // Validate file extension
            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!_allowedExtensions.Contains(extension))
            {
                throw new ArgumentException($"File type not allowed. Allowed types: {string.Join(", ", _allowedExtensions)}");
            }

            // Generate unique filename
            var fileName = Guid.NewGuid().ToString() + extension;
            var filePath = Path.Combine(_uploadPath, fileName);

            // Save file
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            // Return document entity
            return new ProjectDocument
            {
                FileName = file.FileName,
                StoredFileName = fileName,
                ContentType = file.ContentType,
                FileSize = file.Length,
                UploadDate = DateTime.UtcNow
            };
        }

        public Task DeleteFileAsync(string fileName)
        {
            var filePath = Path.Combine(_uploadPath, fileName);
            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }
            return Task.CompletedTask;
        }

        public string GetFileUrl(string fileName)
        {
            return $"/uploads/{fileName}";
        }
    }
}