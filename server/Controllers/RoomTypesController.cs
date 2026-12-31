using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using HostelManagementSystem.DTOs.RoomTypes;
using HostelManagementSystem.Services.Interfaces;

namespace HostelManagementSystem.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Administrator")]
public class RoomTypesController : ControllerBase
{
    private readonly IRoomTypeService _roomTypeService;

    public RoomTypesController(IRoomTypeService roomTypeService)
    {
        _roomTypeService = roomTypeService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAllRoomTypes()
    {
        var roomTypes = await _roomTypeService.GetAllRoomTypesAsync();
        return Ok(roomTypes);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetRoomTypeById(int id)
    {
        var roomType = await _roomTypeService.GetRoomTypeByIdAsync(id);
        
        if (roomType == null)
        {
            return NotFound(new { message = "Room type not found" });
        }

        return Ok(roomType);
    }

    [HttpPost]
    public async Task<IActionResult> CreateRoomType([FromBody] RoomTypeRequestDto request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        try
        {
            var roomType = await _roomTypeService.CreateRoomTypeAsync(request);
            return CreatedAtAction(nameof(GetRoomTypeById), new { id = roomType.RoomTypeId }, roomType);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateRoomType(int id, [FromBody] RoomTypeRequestDto request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        try
        {
            var roomType = await _roomTypeService.UpdateRoomTypeAsync(id, request);
            
            if (roomType == null)
            {
                return NotFound(new { message = "Room type not found" });
            }

            return Ok(roomType);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}
