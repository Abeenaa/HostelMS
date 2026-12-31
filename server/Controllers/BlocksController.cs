using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using HostelManagementSystem.DTOs.Blocks;
using HostelManagementSystem.Services.Interfaces;

namespace HostelManagementSystem.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Administrator")]
public class BlocksController : ControllerBase
{
    private readonly IBlockService _blockService;

    public BlocksController(IBlockService blockService)
    {
        _blockService = blockService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAllBlocks([FromQuery] int? hostelId = null)
    {
        var blocks = await _blockService.GetAllBlocksAsync(hostelId);
        return Ok(blocks);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetBlockById(int id)
    {
        var block = await _blockService.GetBlockByIdAsync(id);
        
        if (block == null)
        {
            return NotFound(new { message = "Block not found" });
        }

        return Ok(block);
    }

    [HttpPost]
    public async Task<IActionResult> CreateBlock([FromBody] BlockRequestDto request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        try
        {
            var block = await _blockService.CreateBlockAsync(request);
            return CreatedAtAction(nameof(GetBlockById), new { id = block.BlockId }, block);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateBlock(int id, [FromBody] BlockRequestDto request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        try
        {
            var block = await _blockService.UpdateBlockAsync(id, request);
            
            if (block == null)
            {
                return NotFound(new { message = "Block not found" });
            }

            return Ok(block);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}
