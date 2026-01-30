using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProjectManagementApp.DAL.Entities;

namespace ProjectManagementApp.DAL.Interfaces
{
    /// Project-specific repository interface
    public interface IProjectRepository : IGenericRepository<Project>
    {
        Task<Project?> GetWithDetailsAsync(int id);
        Task<IEnumerable<Project>> GetFilteredAsync(ProjectFilter filter);
        Task<bool> EmployeeExistsAsync(int employeeId);
    }

    /// Filter parameters for project queries
    public class ProjectFilter
    {
        public string? Name { get; set; }
        public DateTime? StartDateFrom { get; set; }
        public DateTime? StartDateTo { get; set; }
        public int? PriorityFrom { get; set; }
        public int? PriorityTo { get; set; }
        public string? SortBy { get; set; }
        public bool SortDescending { get; set; }
    }
}