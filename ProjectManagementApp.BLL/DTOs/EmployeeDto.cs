using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectManagementApp.BLL.DTOs
{
    /// Data Transfer Object for Employee
    public class EmployeeDto
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string? MiddleName { get; set; }
        public string Email { get; set; } = string.Empty;

        /// Full name of the employee
        public string FullName => $"{LastName} {FirstName} {MiddleName}".Trim();
    }
}
