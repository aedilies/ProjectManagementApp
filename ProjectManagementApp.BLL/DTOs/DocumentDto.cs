using System;

namespace ProjectManagementApp.BLL.DTOs
{
    /// DTO for document representation
    public class DocumentDto
    {
        public int Id { get; set; }
        public string FileName { get; set; } = string.Empty;
        public string ContentType { get; set; } = string.Empty;
        public long FileSize { get; set; }
        public DateTime UploadDate { get; set; }
        public string FileUrl { get; set; } = string.Empty;
        public int ProjectId { get; set; }
    }
}