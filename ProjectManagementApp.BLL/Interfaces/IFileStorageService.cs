using Microsoft.AspNetCore.Http;
using ProjectManagementApp.DAL.Entities;
using System.Threading.Tasks;

namespace ProjectManagementApp.BLL.Interfaces
{
    /// Interface for file storage operations
    public interface IFileStorageService
    {
        Task<ProjectDocument> SaveFileAsync(IFormFile file);
        Task DeleteFileAsync(string fileName);
        string GetFileUrl(string fileName);
    }
}