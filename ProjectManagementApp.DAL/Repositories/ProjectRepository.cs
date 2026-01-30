using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using ProjectManagementApp.DAL.Entities;
using ProjectManagementApp.DAL.Interfaces;

namespace ProjectManagementApp.DAL.Repositories
{
    /// Project repository implementation
    public class ProjectRepository : GenericRepository<Project>, IProjectRepository
    {
        public ProjectRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<Project?> GetWithDetailsAsync(int id)
        {
            return await _context.Projects
                .Include(p => p.Leader)
                .Include(p => p.Executors)
                .Include(p => p.Documents)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<IEnumerable<Project>> GetFilteredAsync(ProjectFilter filter)
        {
            var query = _context.Projects
                .Include(p => p.Leader)
                .Include(p => p.Executors)
                .AsQueryable();

            // Apply filters
            if (!string.IsNullOrWhiteSpace(filter.Name))
            {
                query = query.Where(p => p.Name.Contains(filter.Name));
            }

            if (filter.StartDateFrom.HasValue)
            {
                query = query.Where(p => p.StartDate >= filter.StartDateFrom.Value);
            }

            if (filter.StartDateTo.HasValue)
            {
                query = query.Where(p => p.StartDate <= filter.StartDateTo.Value);
            }

            if (filter.PriorityFrom.HasValue)
            {
                query = query.Where(p => p.Priority >= filter.PriorityFrom.Value);
            }

            if (filter.PriorityTo.HasValue)
            {
                query = query.Where(p => p.Priority <= filter.PriorityTo.Value);
            }

            // Apply sorting
            if (!string.IsNullOrWhiteSpace(filter.SortBy))
            {
                query = filter.SortBy.ToLower() switch
                {
                    "name" => filter.SortDescending
                        ? query.OrderByDescending(p => p.Name)
                        : query.OrderBy(p => p.Name),
                    "startdate" => filter.SortDescending
                        ? query.OrderByDescending(p => p.StartDate)
                        : query.OrderBy(p => p.StartDate),
                    "priority" => filter.SortDescending
                        ? query.OrderByDescending(p => p.Priority)
                        : query.OrderBy(p => p.Priority),
                    _ => query
                };
            }

            return await query.ToListAsync();
        }

        public async Task<bool> EmployeeExistsAsync(int employeeId)
        {
            return await _context.Employees.AnyAsync(e => e.Id == employeeId);
        }
    }
}