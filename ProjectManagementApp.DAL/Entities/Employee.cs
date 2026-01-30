using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;


namespace ProjectManagementApp.DAL.Entities
{
    /// Represents an employee entity in the database
    public class Employee
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string LastName { get; set; } = string.Empty;

        [MaxLength(100)]
        public string? MiddleName { get; set; }

        [Required]
        [EmailAddress]
        [MaxLength(255)]
        public string Email { get; set; } = string.Empty;

        // Navigation properties
        public virtual ICollection<Project> ProjectsAsLeader { get; set; } = new List<Project>();
        public virtual ICollection<Project> ProjectsAsExecutor { get; set; } = new List<Project>();
    }
}
