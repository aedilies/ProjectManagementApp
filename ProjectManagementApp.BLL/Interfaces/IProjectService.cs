using ProjectManagementApp.BLL.DTOs;
using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ProjectManagementApp.BLL.Interfaces
{
    /// Interface for project business logic operations
    public interface IProjectService
    {
        Task<ProjectDto> CreateProjectAsync(CreateUpdateProjectDto projectDto);
        Task<ProjectDto?> GetProjectAsync(int id);
        Task<IEnumerable<ProjectDto>> GetProjectsAsync(ProjectFilterDto filter);
        Task UpdateProjectAsync(int id, CreateUpdateProjectDto projectDto);
        Task DeleteProjectAsync(int id);
        Task AddExecutorAsync(int projectId, int employeeId);
        Task RemoveExecutorAsync(int projectId, int employeeId);
        Task<DocumentDto> UploadDocumentAsync(int projectId, IFormFile file);
        Task DeleteDocumentAsync(int documentId);
    }
}