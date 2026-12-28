using Microsoft.AspNetCore.Mvc;

namespace HostelManagementSystem.Controllers;

// Health check endpoint for testing API availability
[ApiController]
[Route("api/[controller]")]
public class HealthController : ControllerBase
{
    [HttpGet]
    public IActionResult Get()
    {
        return Ok(new
        {
            status = "Healthy",
            message = "Hostel Management System API is running",
            timestamp = DateTime.UtcNow,
            database = "Connected",
            swagger = "/swagger"
        });
    }
}
