using Microsoft.EntityFrameworkCore;
using HostelManagementSystem.Data;
using HostelManagementSystem.DTOs.Blocks;
using HostelManagementSystem.Models;
using HostelManagementSystem.Services.Interfaces;

namespace HostelManagementSystem.Services;

// Manages hostel blocks/wings
public class BlockService : IBlockService
{
    private readonly HostelDbContext _context;

    public BlockService(HostelDbContext context)
    {
        _context = context;
    }

    public async Task<List<BlockResponseDto>> GetAllBlocksAsync(int? hostelId = null)
    {
        var query = _context.Blocks
            .Include(b => b.Hostel)
            .Include(b => b.Rooms)
            .AsQueryable();

        if (hostelId.HasValue)
        {
            query = query.Where(b => b.HostelId == hostelId.Value);
        }

        var blocks = await query.ToListAsync();

        return blocks.Select(b => new BlockResponseDto
        {
            BlockId = b.BlockId,
            HostelId = b.HostelId,
            HostelName = b.Hostel.HostelName,
            BlockName = b.BlockName,
            RoomCount = b.Rooms.Count
        }).ToList();
    }

    public async Task<BlockResponseDto?> GetBlockByIdAsync(int blockId)
    {
        var block = await _context.Blocks
            .Include(b => b.Hostel)
            .Include(b => b.Rooms)
            .FirstOrDefaultAsync(b => b.BlockId == blockId);

        if (block == null)
            return null;

        return new BlockResponseDto
        {
            BlockId = block.BlockId,
            HostelId = block.HostelId,
            HostelName = block.Hostel.HostelName,
            BlockName = block.BlockName,
            RoomCount = block.Rooms.Count
        };
    }

    public async Task<BlockResponseDto> CreateBlockAsync(BlockRequestDto request)
    {
        var hostel = await _context.Hostels.FindAsync(request.HostelId);
        if (hostel == null)
        {
            throw new InvalidOperationException("Hostel not found");
        }

        // BR-05: Block name unique within hostel
        var existingBlock = await _context.Blocks
            .FirstOrDefaultAsync(b => b.HostelId == request.HostelId && b.BlockName == request.BlockName);

        if (existingBlock != null)
        {
            throw new InvalidOperationException("Block name already exists in this hostel");
        }

        var block = new Block
        {
            HostelId = request.HostelId,
            BlockName = request.BlockName
        };

        _context.Blocks.Add(block);
        await _context.SaveChangesAsync();

        await _context.Entry(block).Reference(b => b.Hostel).LoadAsync();

        return new BlockResponseDto
        {
            BlockId = block.BlockId,
            HostelId = block.HostelId,
            HostelName = block.Hostel.HostelName,
            BlockName = block.BlockName,
            RoomCount = 0
        };
    }

    public async Task<BlockResponseDto?> UpdateBlockAsync(int blockId, BlockRequestDto request)
    {
        var block = await _context.Blocks
            .Include(b => b.Hostel)
            .Include(b => b.Rooms)
            .FirstOrDefaultAsync(b => b.BlockId == blockId);

        if (block == null)
            return null;

        var hostel = await _context.Hostels.FindAsync(request.HostelId);
        if (hostel == null)
        {
            throw new InvalidOperationException("Hostel not found");
        }

        // BR-05: Block name unique within hostel
        var duplicate = await _context.Blocks
            .FirstOrDefaultAsync(b => b.HostelId == request.HostelId && 
                                     b.BlockName == request.BlockName && 
                                     b.BlockId != blockId);

        if (duplicate != null)
        {
            throw new InvalidOperationException("Block name already exists in this hostel");
        }

        block.HostelId = request.HostelId;
        block.BlockName = request.BlockName;

        await _context.SaveChangesAsync();

        return new BlockResponseDto
        {
            BlockId = block.BlockId,
            HostelId = block.HostelId,
            HostelName = block.Hostel.HostelName,
            BlockName = block.BlockName,
            RoomCount = block.Rooms.Count
        };
    }
}
