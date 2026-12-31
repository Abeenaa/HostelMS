using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using HostelManagementSystem.DTOs.Applications;
using HostelManagementSystem.Services.Interfaces;

namespace HostelManagementSystem.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ApplicationsController : ControllerBase
{
    private readonly IApplicationService _applicationService;

    public ApplicationsController(IApplicationService applicationService)
    {
        _applicationService = applicationService;
    }

    [HttpPost]
    [Authorize(Roles = "Student")]
    public async Task<IActionResult> SubmitApplication([FromBody] SubmitApplicationRequestDto request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
        {
            return Unauthorized(new { message = "Invalid token" });
        }

        try
        {
            var application = await _applicationService.SubmitApplicationAsync(userId, request);
            return CreatedAtAction(nameof(GetApplicationById), new { id = application.ApplicationId }, application);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet("my")]
    [Authorize(Roles = "Student")]
    public async Task<IActionResult> GetMyApplications()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
        {
            return Unauthorized(new { message = "Invalid token" });
        }

        try
        {
            var applications = await _applicationService.GetMyApplicationsAsync(userId);
            return Ok(applications);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet]
    [Authorize(Roles = "Administrator,Warden")]
    public async Task<IActionResult> GetAllApplications([FromQuery] string? status = null)
    {
        var applications = await _applicationService.GetAllApplicationsAsync(status);
        return Ok(applications);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetApplicationById(int id)
    {
        var application = await _applicationService.GetApplicationByIdAsync(id);
        
        if (application == null)
        {
            return NotFound(new { message = "Application not found" });
        }

        // Students can only view their own applications
        var userRole = User.FindFirst(ClaimTypes.Role)?.Value;
        if (userRole == "Student")
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
            {
                return Unauthorized(new { message = "Invalid token" });
            }

            var student = await _applicationService.GetMyApplicationsAsync(userId);
            if (!student.Any(a => a.ApplicationId == id))
            {
                return Forbid();
            }
        }

        return Ok(application);
    }

    [HttpPut("{id}/approve")]
    [Authorize(Roles = "Administrator,Warden")]
    public async Task<IActionResult> ApproveApplication(int id)
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
        {
            return Unauthorized(new { message = "Invalid token" });
        }

        try
        {
            var application = await _applicationService.ApproveApplicationAsync(id, userId);
            
            if (application == null)
            {
                return NotFound(new { message = "Application not found" });
            }

            return Ok(application);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPut("{id}/reject")]
    [Authorize(Roles = "Administrator,Warden")]
    public async Task<IActionResult> RejectApplication(int id, [FromBody] RejectApplicationRequestDto request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
        {
            return Unauthorized(new { message = "Invalid token" });
        }

        try
        {
            var application = await _applicationService.RejectApplicationAsync(id, userId, request);
            
            if (application == null)
            {
                return NotFound(new { message = "Application not found" });
            }

            return Ok(application);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}
