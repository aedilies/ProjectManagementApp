namespace ProjectManagementApp.BLL.DTOs
{
    /// DTO for project filtering
    public class ProjectFilterDto
    {
        public string? Name { get; set; }
        public DateTime? StartDateFrom { get; set; }
        public DateTime? StartDateTo { get; set; }
        public int? PriorityFrom { get; set; }
        public int? PriorityTo { get; set; }
        public string? SortBy { get; set; }
        public bool SortDescending { get; set; }
        public int? LeaderId { get; set; }
    }
}