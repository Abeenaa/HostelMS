using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using HostelManagementSystem.DTOs.Hostels;
using HostelManagementSystem.Services.Interfaces;

namespace HostelManagementSystem.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Administrator")]
public class HostelsController : ControllerBase
{
    private readonly IHostelService _hostelService;

    public HostelsController(IHostelService hostelService)
    {
        _hostelService = hostelService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAllHostels()
    {
        var hostels = await _hostelService.GetAllHostelsAsync();
        return Ok(hostels);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetHostelById(int id)
    {
        var hostel = await _hostelService.GetHostelByIdAsync(id);
        
        if (hostel == null)
        {
            return NotFound(new { message = "Hostel not found" });
        }

        return Ok(hostel);
    }

    [HttpPost]
    public async Task<IActionResult> CreateHostel([FromBody] HostelRequestDto request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        try
        {
            var hostel = await _hostelService.CreateHostelAsync(request);
            return CreatedAtAction(nameof(GetHostelById), new { id = hostel.HostelId }, hostel);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateHostel(int id, [FromBody] HostelRequestDto request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        try
        {
            var hostel = await _hostelService.UpdateHostelAsync(id, request);
            
            if (hostel == null)
            {
                return NotFound(new { message = "Hostel not found" });
            }

            return Ok(hostel);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}
