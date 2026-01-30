using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using ProjectManagementApp.DAL.Entities;

namespace ProjectManagementApp.DAL
{
    /// Database context for Entity Framework Core
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Project> Projects { get; set; }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<ProjectDocument> ProjectDocuments { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure many-to-many relationship between Project and Employee
            modelBuilder.Entity<Project>()
                .HasMany(p => p.Executors)
                .WithMany(e => e.ProjectsAsExecutor)
                .UsingEntity<Dictionary<string, object>>(
                    "ProjectExecutors",
                    j => j.HasOne<Employee>().WithMany().HasForeignKey("EmployeeId"),
                    j => j.HasOne<Project>().WithMany().HasForeignKey("ProjectId"),
                    j =>
                    {
                        j.HasKey("ProjectId", "EmployeeId");
                        j.ToTable("ProjectExecutors");
                    });

            // Configure one-to-many relationship for Project Leader
            modelBuilder.Entity<Project>()
                .HasOne(p => p.Leader)
                .WithMany(e => e.ProjectsAsLeader)
                .HasForeignKey(p => p.LeaderId)
                .OnDelete(DeleteBehavior.Restrict);

            // Configure one-to-many relationship for Documents
            modelBuilder.Entity<ProjectDocument>()
                .HasOne(d => d.Project)
                .WithMany(p => p.Documents)
                .HasForeignKey(d => d.ProjectId)
                .OnDelete(DeleteBehavior.Cascade);

            // Seed initial data
            SeedData(modelBuilder);
        }

        private void SeedData(ModelBuilder modelBuilder)
        {
            // Seed employees
            var employees = new List<Employee>
            {
                new Employee { Id = 1, FirstName = "John", LastName = "Doe", Email = "john.doe@company.com" },
                new Employee { Id = 2, FirstName = "Jane", LastName = "Smith", Email = "jane.smith@company.com" },
                new Employee { Id = 3, FirstName = "Robert", LastName = "Johnson", Email = "robert.j@company.com" },
                new Employee { Id = 4, FirstName = "Emily", LastName = "Davis", Email = "emily.d@company.com" },
                new Employee { Id = 5, FirstName = "Michael", LastName = "Wilson", Email = "michael.w@company.com" }
            };

            modelBuilder.Entity<Employee>().HasData(employees);
        }
    }
}