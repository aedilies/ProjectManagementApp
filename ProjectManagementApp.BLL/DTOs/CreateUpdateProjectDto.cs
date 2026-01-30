using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ProjectManagementApp.BLL.DTOs
{
    /// DTO for creating or updating a project
    public class CreateUpdateProjectDto
    {
        [Required(ErrorMessage = "Project name is required")]
        [MaxLength(200, ErrorMessage = "Project name cannot exceed 200 characters")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Customer company is required")]
        [MaxLength(200, ErrorMessage = "Customer company cannot exceed 200 characters")]
        public string CustomerCompany { get; set; } = string.Empty;

        [Required(ErrorMessage = "Executor company is required")]
        [MaxLength(200, ErrorMessage = "Executor company cannot exceed 200 characters")]
        public string ExecutorCompany { get; set; } = string.Empty;

        [Required(ErrorMessage = "Start date is required")]
        public DateTime StartDate { get; set; }

        [Required(ErrorMessage = "End date is required")]
        public DateTime EndDate { get; set; }

        [Required(ErrorMessage = "Priority is required")]
        [Range(1, 10, ErrorMessage = "Priority must be between 1 and 10")]
        public int Priority { get; set; }

        [Required(ErrorMessage = "Leader is required")]
        public int LeaderId { get; set; }

        public List<int> ExecutorIds { get; set; } = new List<int>();
    }
}