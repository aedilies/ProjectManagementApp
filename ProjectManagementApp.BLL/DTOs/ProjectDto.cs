using System;
using System.Collections.Generic;

namespace ProjectManagementApp.BLL.DTOs
{
    /// DTO for project representation
    public class ProjectDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string CustomerCompany { get; set; } = string.Empty;
        public string ExecutorCompany { get; set; } = string.Empty;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int Priority { get; set; }
        public int LeaderId { get; set; }
        public string LeaderName { get; set; } = string.Empty;
        public string LeaderEmail { get; set; } = string.Empty;
        public List<int> ExecutorIds { get; set; } = new List<int>();
        public List<string> ExecutorNames { get; set; } = new List<string>();
        public int DocumentCount { get; set; }
    }
}