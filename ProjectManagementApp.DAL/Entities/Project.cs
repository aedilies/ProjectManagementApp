using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProjectManagementApp.DAL.Entities
{
    /// Represents a project entity in the database
    public class Project
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(200)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [MaxLength(200)]
        public string CustomerCompany { get; set; } = string.Empty;

        [Required]
        [MaxLength(200)]
        public string ExecutorCompany { get; set; } = string.Empty;

        [Required]
        public DateTime StartDate { get; set; }

        [Required]
        public DateTime EndDate { get; set; }

        [Required]
        [Range(1, 10)]
        public int Priority { get; set; }

        // Foreign key for leader
        public int LeaderId { get; set; }

        // Navigation property for leader
        [ForeignKey("LeaderId")]
        public virtual Employee Leader { get; set; } = null!;

        // Many-to-many relationship with employees (executors)
        public virtual ICollection<Employee> Executors { get; set; } = new List<Employee>();

        // Project documents
        public virtual ICollection<ProjectDocument> Documents { get; set; } = new List<ProjectDocument>();
    }
}