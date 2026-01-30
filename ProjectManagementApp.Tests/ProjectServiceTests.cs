using Moq;
using AutoMapper;
using Xunit;
using FluentAssertions;
using ProjectManagementApp.BLL.DTOs;
using ProjectManagementApp.BLL.Services;
using ProjectManagementApp.DAL.Entities;
using ProjectManagementApp.DAL.Interfaces;
using System.ComponentModel.DataAnnotations;

namespace ProjectManagementApp.Tests
{
    public class ProjectServiceTests
    {
        private readonly Mock<IProjectRepository> _mockProjectRepo;
        private readonly Mock<IGenericRepository<Employee>> _mockEmployeeRepo;
        private readonly Mock<IMapper> _mockMapper;
        private readonly ProjectService _service;

        public ProjectServiceTests()
        {
            _mockProjectRepo = new Mock<IProjectRepository>();
            _mockEmployeeRepo = new Mock<IGenericRepository<Employee>>();
            _mockMapper = new Mock<IMapper>();

            _service = new ProjectService(
                _mockProjectRepo.Object,
                _mockEmployeeRepo.Object,
                null, // document repo
                _mockMapper.Object,
                null  // file storage
            );
        }

        [Fact]
        public async Task CreateProject_WithValidData_ReturnsProjectDto()
        {
            // Arrange
            var projectDto = new CreateUpdateProjectDto
            {
                Name = "Test Project",
                LeaderId = 1,
                StartDate = DateTime.Now,
                EndDate = DateTime.Now.AddDays(30),
                Priority = 5
            };

            var leader = new Employee { Id = 1, FirstName = "John", LastName = "Doe" };
            var project = new Project { Id = 1, Name = "Test Project" };
            var expectedDto = new ProjectDto { Id = 1, Name = "Test Project" };

            _mockEmployeeRepo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(leader);
            _mockMapper.Setup(m => m.Map<Project>(projectDto)).Returns(project);
            _mockMapper.Setup(m => m.Map<ProjectDto>(project)).Returns(expectedDto);

            // Act
            var result = await _service.CreateProjectAsync(projectDto);

            // Assert
            result.Should().NotBeNull();
            result.Id.Should().Be(1);
            result.Name.Should().Be("Test Project");
            _mockProjectRepo.Verify(r => r.AddAsync(It.IsAny<Project>()), Times.Once);
            _mockProjectRepo.Verify(r => r.SaveChangesAsync(), Times.Once);
        }

        [Fact]
        public async Task CreateProject_WithInvalidDates_ThrowsValidationException()
        {
            // Arrange
            var projectDto = new CreateUpdateProjectDto
            {
                Name = "Test Project",
                LeaderId = 1,
                StartDate = DateTime.Now.AddDays(10),
                EndDate = DateTime.Now, // End date before start date
                Priority = 5
            };

            var leader = new Employee { Id = 1, FirstName = "John", LastName = "Doe" };
            _mockEmployeeRepo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(leader);

            // Act & Assert
            await Assert.ThrowsAsync<ValidationException>(() =>
                _service.CreateProjectAsync(projectDto));
        }

        [Fact]
        public async Task GetProject_WithNonExistentId_ReturnsNull()
        {
            // Arrange
            _mockProjectRepo.Setup(r => r.GetWithDetailsAsync(999))
                .ReturnsAsync((Project)null);

            // Act
            var result = await _service.GetProjectAsync(999);

            // Assert
            result.Should().BeNull();
        }
    }
}