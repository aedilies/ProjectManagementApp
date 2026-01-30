
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProjectManagementApp.DAL;
using ProjectManagementApp.DAL.Entities;

namespace ProjectManagementApp.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeesController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public EmployeesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/employees/search?query=john
        [HttpGet("search")]
        // [AllowAnonymous] // Allow search for wizard
        public async Task<IActionResult> SearchEmployees([FromQuery] string query)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(query))
                {
                    // Return empty list if no query
                    return Ok(new List<object>());
                }

                var employeesQuery = _context.Employees.AsQueryable();

                // Search by any part of the name or email
                employeesQuery = employeesQuery.Where(e =>
                    e.FirstName.StartsWith(query) ||
                    e.LastName.StartsWith(query) ||
                    e.Email.StartsWith(query) ||
                    (e.MiddleName != null && e.MiddleName.StartsWith(query)) ||
                    e.FirstName.Contains(query) ||
                    e.LastName.Contains(query) ||
                    e.Email.Contains(query) ||
                    (e.MiddleName != null && e.MiddleName.Contains(query)));

                var employees = await employeesQuery
                    .Select(e => new
                    {
                        id = e.Id,
                        firstName = e.FirstName,
                        lastName = e.LastName,
                        middleName = e.MiddleName,
                        email = e.Email,
                        fullName = $"{e.LastName} {e.FirstName} {e.MiddleName}".Trim()
                    })
                    .OrderBy(e => e.lastName)
                    .ThenBy(e => e.firstName)
                    .Take(20)
                    .ToListAsync();

                return Ok(employees);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }

        // GET: api/employees
        [HttpGet]
        public async Task<IActionResult> GetAllEmployees()
        {
            try
            {
                var employees = await _context.Employees
                    .Select(e => new
                    {
                        id = e.Id,
                        firstName = e.FirstName,
                        lastName = e.LastName,
                        middleName = e.MiddleName,
                        email = e.Email,
                        fullName = $"{e.LastName} {e.FirstName} {e.MiddleName}".Trim()
                    })
                    .OrderBy(e => e.lastName)
                    .ThenBy(e => e.firstName)
                    .ToListAsync();

                return Ok(employees);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }

        // POST: api/employees
        [HttpPost]
        // [Authorize(Roles = "Director")]
        public async Task<ActionResult<Employee>> CreateEmployee(Employee employee)
        {
            _context.Employees.Add(employee);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetAllEmployees), new { id = employee.Id }, employee);
        }

        // PUT: api/employees/5
        [HttpPut("{id}")]
        // [Authorize(Roles = "Director")]
        public async Task<IActionResult> UpdateEmployee(int id, Employee employee)
        {
            if (id != employee.Id) return BadRequest();

            _context.Entry(employee).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        // DELETE: api/employees/5
        [HttpDelete("{id}")]
        // [Authorize(Roles = "Director")]
        public async Task<IActionResult> DeleteEmployee(int id)
        {
            var employee = await _context.Employees.FindAsync(id);
            if (employee == null) return NotFound();

            _context.Employees.Remove(employee);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}