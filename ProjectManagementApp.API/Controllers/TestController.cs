using Microsoft.AspNetCore.Mvc;

namespace ProjectManagementApp.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TestController : ControllerBase
    {
        [HttpGet("check-db")]
        public IActionResult CheckDatabase()
        {
            return Ok(new
            {
                message = "API is working!",
                timestamp = DateTime.Now,
                version = "1.0.0"
            });
        }
    }
}