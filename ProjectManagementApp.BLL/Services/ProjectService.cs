using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using ProjectManagementApp.BLL.DTOs;
using ProjectManagementApp.BLL.Interfaces;
using ProjectManagementApp.DAL.Entities;
using ProjectManagementApp.DAL.Interfaces;
using System.ComponentModel.DataAnnotations;

namespace ProjectManagementApp.BLL.Services
{
    /// Service for project business logic
    public class ProjectService : IProjectService
    {
        private readonly IProjectRepository _projectRepository;
        private readonly IGenericRepository<Employee> _employeeRepository;
        private readonly IGenericRepository<ProjectDocument> _documentRepository;
        private readonly IMapper _mapper;
        private readonly IFileStorageService _fileStorageService;

        public ProjectService(
            IProjectRepository projectRepository,
            IGenericRepository<Employee> employeeRepository,
            IGenericRepository<ProjectDocument> documentRepository,
            IMapper mapper,
            IFileStorageService fileStorageService)
        {
            _projectRepository = projectRepository;
            _employeeRepository = employeeRepository;
            _documentRepository = documentRepository;
            _mapper = mapper;
            _fileStorageService = fileStorageService;
        }

        public async Task<ProjectDto> CreateProjectAsync(CreateUpdateProjectDto projectDto)
        {
            // Validate dates
            if (projectDto.StartDate >= projectDto.EndDate)
            {
                throw new ValidationException("End date must be after start date");
            }

            // Check if leader exists
            var leader = await _employeeRepository.GetByIdAsync(projectDto.LeaderId);
            if (leader == null)
            {
                throw new ArgumentException($"Employee with ID {projectDto.LeaderId} not found");
            }

            // Map DTO to entity
            var project = _mapper.Map<Project>(projectDto);
            project.Leader = leader;

            // Add executors
            foreach (var executorId in projectDto.ExecutorIds)
            {
                var executor = await _employeeRepository.GetByIdAsync(executorId);
                if (executor != null && !project.Executors.Any(e => e.Id == executorId))
                {
                    project.Executors.Add(executor);
                }
            }

            await _projectRepository.AddAsync(project);
            await _projectRepository.SaveChangesAsync();

            return await GetProjectAsync(project.Id);
        }

        public async Task<ProjectDto?> GetProjectAsync(int id)
        {
            var project = await _projectRepository.GetWithDetailsAsync(id);
            if (project == null) return null;

            var dto = _mapper.Map<ProjectDto>(project);
            dto.LeaderName = $"{project.Leader.LastName} {project.Leader.FirstName}";
            dto.LeaderEmail = project.Leader.Email;
            dto.ExecutorNames = project.Executors
                .Select(e => $"{e.LastName} {e.FirstName}")
                .ToList();
            dto.DocumentCount = project.Documents?.Count ?? 0;

            return dto;
        }

        public async Task<IEnumerable<ProjectDto>> GetProjectsAsync(ProjectFilterDto filter)
        {
            // Convert BLL filter to DAL filter
            var dalFilter = new ProjectManagementApp.DAL.Interfaces.ProjectFilter
            {
                Name = filter.Name,
                StartDateFrom = filter.StartDateFrom,
                StartDateTo = filter.StartDateTo,
                PriorityFrom = filter.PriorityFrom,
                PriorityTo = filter.PriorityTo,
                SortBy = filter.SortBy,
                SortDescending = filter.SortDescending
            };

            var projects = await _projectRepository.GetFilteredAsync(dalFilter);
            var dtos = new List<ProjectDto>();

            foreach (var project in projects)
            {
                var dto = _mapper.Map<ProjectDto>(project);
                dto.LeaderName = $"{project.Leader?.LastName} {project.Leader?.FirstName}";
                dto.LeaderEmail = project.Leader?.Email ?? string.Empty;
                dto.ExecutorNames = project.Executors?
                    .Select(e => $"{e.LastName} {e.FirstName}")
                    .ToList() ?? new List<string>();
                dtos.Add(dto);
            }

            return dtos;
        }

        public async Task UpdateProjectAsync(int id, CreateUpdateProjectDto projectDto)
        {
            var project = await _projectRepository.GetWithDetailsAsync(id);
            if (project == null)
            {
                throw new ArgumentException($"Project with ID {id} not found");
            }

            // Validate dates
            if (projectDto.StartDate >= projectDto.EndDate)
            {
                throw new ValidationException("End date must be after start date");
            }

            // Check if leader exists
            var leader = await _employeeRepository.GetByIdAsync(projectDto.LeaderId);
            if (leader == null)
            {
                throw new ArgumentException($"Employee with ID {projectDto.LeaderId} not found");
            }

            // Update basic properties
            project.Name = projectDto.Name;
            project.CustomerCompany = projectDto.CustomerCompany;
            project.ExecutorCompany = projectDto.ExecutorCompany;
            project.StartDate = projectDto.StartDate;
            project.EndDate = projectDto.EndDate;
            project.Priority = projectDto.Priority;
            project.Leader = leader;

            // Update executors
            project.Executors.Clear();
            foreach (var executorId in projectDto.ExecutorIds)
            {
                var executor = await _employeeRepository.GetByIdAsync(executorId);
                if (executor != null)
                {
                    project.Executors.Add(executor);
                }
            }

            _projectRepository.Update(project);
            await _projectRepository.SaveChangesAsync();
        }

        public async Task DeleteProjectAsync(int id)
        {
            var project = await _projectRepository.GetWithDetailsAsync(id);
            if (project == null)
            {
                throw new ArgumentException($"Project with ID {id} not found");
            }

            // Delete associated documents
            foreach (var document in project.Documents)
            {
                await _fileStorageService.DeleteFileAsync(document.StoredFileName);
            }

            _projectRepository.Delete(project);
            await _projectRepository.SaveChangesAsync();
        }

        public async Task AddExecutorAsync(int projectId, int employeeId)
        {
            var project = await _projectRepository.GetWithDetailsAsync(projectId);
            if (project == null)
            {
                throw new ArgumentException($"Project with ID {projectId} not found");
            }

            var employee = await _employeeRepository.GetByIdAsync(employeeId);
            if (employee == null)
            {
                throw new ArgumentException($"Employee with ID {employeeId} not found");
            }

            if (!project.Executors.Any(e => e.Id == employeeId))
            {
                project.Executors.Add(employee);
                _projectRepository.Update(project);
                await _projectRepository.SaveChangesAsync();
            }
        }

        public async Task RemoveExecutorAsync(int projectId, int employeeId)
        {
            var project = await _projectRepository.GetWithDetailsAsync(projectId);
            if (project == null)
            {
                throw new ArgumentException($"Project with ID {projectId} not found");
            }

            var executor = project.Executors.FirstOrDefault(e => e.Id == employeeId);
            if (executor != null)
            {
                project.Executors.Remove(executor);
                _projectRepository.Update(project);
                await _projectRepository.SaveChangesAsync();
            }
        }

        public async Task<DocumentDto> UploadDocumentAsync(int projectId, IFormFile file)
        {
            var project = await _projectRepository.GetByIdAsync(projectId);
            if (project == null)
            {
                throw new ArgumentException($"Project with ID {projectId} not found");
            }

            // Save file using storage service
            var document = await _fileStorageService.SaveFileAsync(file);
            document.ProjectId = projectId;

            await _documentRepository.AddAsync(document);
            await _documentRepository.SaveChangesAsync();

            return _mapper.Map<DocumentDto>(document);
        }

        public async Task DeleteDocumentAsync(int documentId)
        {
            var document = await _documentRepository.GetByIdAsync(documentId);
            if (document == null)
            {
                throw new ArgumentException($"Document with ID {documentId} not found");
            }

            // Delete file from storage
            await _fileStorageService.DeleteFileAsync(document.StoredFileName);

            // Delete from database
            _documentRepository.Delete(document);
            await _documentRepository.SaveChangesAsync();
        }
    }
}