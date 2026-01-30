using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProjectManagementApp.BLL.DTOs;
using ProjectManagementApp.BLL.Interfaces;
using System.ComponentModel.DataAnnotations;

namespace ProjectManagementApp.API.Controllers
{
    /// A controller for project management
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    [Consumes("application/json")]

    // [Authorize(Roles = "Director,ProjectManager,Employee")]
    public class ProjectsController : ControllerBase
    {
        private readonly IProjectService _projectService;
        private readonly ILogger<ProjectsController> _logger;

        public ProjectsController(
            IProjectService projectService,
            ILogger<ProjectsController> logger)
        {
            _projectService = projectService;
            _logger = logger;
        }

        /// Get a list of projects with filtering
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<ProjectDto>), 200)]
        public async Task<ActionResult<IEnumerable<ProjectDto>>> GetProjects(
            [FromQuery] ProjectFilterDto filter)
        {
            try
            {
                _logger.LogInformation("Получение проектов с фильтром: {@Filter}", filter);
                var projects = await _projectService.GetProjectsAsync(filter);
                return Ok(projects);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при получении проектов");
                return StatusCode(500, new { error = "Внутренняя ошибка сервера" });
            }
        }

        /// Get a project by ID
        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(ProjectDto), 200)]
        [ProducesResponseType(404)]
        public async Task<ActionResult<ProjectDto>> GetProject(int id)
        {
            try
            {
                _logger.LogInformation("Получение проекта с ID: {Id}", id);
                var project = await _projectService.GetProjectAsync(id);

                if (project == null)
                {
                    return NotFound(new { error = $"Проект с ID {id} не найден" });
                }

                return Ok(project);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при получении проекта с ID: {Id}", id);
                return StatusCode(500, new { error = "Внутренняя ошибка сервера" });
            }
        }

        /// Create a new project
        [HttpPost]
        [ProducesResponseType(typeof(ProjectDto), 201)]
        [ProducesResponseType(typeof(ValidationProblemDetails), 400)]
        // [Authorize(Roles = "Director,ProjectManager")]
        public async Task<ActionResult<ProjectDto>> CreateProject(
            [FromBody] CreateUpdateProjectDto projectDto)
        {
            try
            {
                _logger.LogInformation("Создание проекта: {@ProjectDto}", projectDto);

                // Model validation
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var createdProject = await _projectService.CreateProjectAsync(projectDto);

                _logger.LogInformation("Проект создан успешно. ID: {Id}", createdProject.Id);

                return CreatedAtAction(
                    nameof(GetProject),
                    new { id = createdProject.Id },
                    createdProject);
            }
            catch (ValidationException ex)
            {
                _logger.LogWarning(ex, "Ошибка валидации при создании проекта");
                return BadRequest(new { error = ex.Message });
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning(ex, "Аргументная ошибка при создании проекта");
                return BadRequest(new { error = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при создании проекта");
                return StatusCode(500, new { error = "Ошибка при создании проекта" });
            }
        }

        /// Update project
        [HttpPut("{id:int}")]
        [ProducesResponseType(204)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> UpdateProject(
            int id,
            [FromBody] CreateUpdateProjectDto projectDto)
        {
            try
            {
                _logger.LogInformation("Обновление проекта ID: {Id}", id);

                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                await _projectService.UpdateProjectAsync(id, projectDto);
                return NoContent();
            }
            catch (ValidationException ex)
            {
                _logger.LogWarning(ex, "Ошибка валидации при обновлении проекта ID: {Id}", id);
                return BadRequest(new { error = ex.Message });
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning(ex, "Проект не найден ID: {Id}", id);
                return NotFound(new { error = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при обновлении проекта ID: {Id}", id);
                return StatusCode(500, new { error = "Ошибка при обновлении проекта" });
            }
        }

        /// Delete project
        [HttpDelete("{id:int}")]
        [ProducesResponseType(204)]
        [ProducesResponseType(404)]
        // [Authorize(Roles = "Director")]
        public async Task<IActionResult> DeleteProject(int id) 
        {
            try
            {
                _logger.LogInformation("Удаление проекта ID: {Id}", id);
                await _projectService.DeleteProjectAsync(id);
                return NoContent();
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning(ex, "Проект не найден ID: {Id}", id);
                return NotFound(new { error = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при удалении проекта ID: {Id}", id);
                return StatusCode(500, new { error = "Ошибка при удалении проекта" });
            }
        }

        /// Add executor to a project
        [HttpPost("{projectId:int}/executors/{employeeId:int}")]
        [ProducesResponseType(204)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> AddExecutor(int projectId, int employeeId)
        {
            try
            {
                _logger.LogInformation(
                    "Добавление исполнителя {EmployeeId} к проекту {ProjectId}",
                    employeeId, projectId);

                await _projectService.AddExecutorAsync(projectId, employeeId);
                return NoContent();
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning(ex, "Ошибка при добавлении исполнителя");
                return BadRequest(new { error = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при добавлении исполнителя");
                return StatusCode(500, new { error = "Ошибка при добавлении исполнителя" });
            }
        }

        /// Remove executor from a project
        [HttpDelete("{projectId:int}/executors/{employeeId:int}")]
        [ProducesResponseType(204)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> RemoveExecutor(int projectId, int employeeId)
        {
            try
            {
                _logger.LogInformation(
                    "Удаление исполнителя {EmployeeId} из проекта {ProjectId}",
                    employeeId, projectId);

                await _projectService.RemoveExecutorAsync(projectId, employeeId);
                return NoContent();
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning(ex, "Ошибка при удалении исполнителя");
                return BadRequest(new { error = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при удалении исполнителя");
                return StatusCode(500, new { error = "Ошибка при удалении исполнителя" });
            }
        }

        /// Upload a document for the project
        [HttpPost("{projectId:int}/documents")]
        [Consumes("multipart/form-data")]
        [ProducesResponseType(typeof(DocumentDto), 200)]
        [ProducesResponseType(400)]
        public async Task<ActionResult<DocumentDto>> UploadDocument(
            int projectId,
            IFormFile file)
        {
            try
            {
                _logger.LogInformation(
                    "Загрузка документа для проекта {ProjectId}. Файл: {FileName}",
                    projectId, file?.FileName);

                if (file == null || file.Length == 0)
                {
                    return BadRequest(new { error = "Файл не предоставлен" });
                }

                var document = await _projectService.UploadDocumentAsync(projectId, file);
                return Ok(document);
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning(ex, "Ошибка при загрузке документа");
                return BadRequest(new { error = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при загрузке документа");
                return StatusCode(500, new
                {
                    error = "Ошибка при загрузке документа",
                    details = ex.Message
                });
            }
        }

        /// Delete document
        [HttpDelete("documents/{documentId:int}")]
        [ProducesResponseType(204)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> DeleteDocument(int documentId)
        {
            try
            {
                _logger.LogInformation("Удаление документа ID: {DocumentId}", documentId);
                await _projectService.DeleteDocumentAsync(documentId);
                return NoContent();
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning(ex, "Документ не найден ID: {DocumentId}", documentId);
                return NotFound(new { error = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при удалении документа ID: {DocumentId}", documentId);
                return StatusCode(500, new { error = "Ошибка при удалении документа" });
            }
        }
    }
}