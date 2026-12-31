using Microsoft.EntityFrameworkCore;
using HostelManagementSystem.Data;
using HostelManagementSystem.DTOs.Rooms;
using HostelManagementSystem.Models;
using HostelManagementSystem.Services.Interfaces;

namespace HostelManagementSystem.Services;

// Manages rooms with capacity and status tracking
public class RoomService : IRoomService
{
    private readonly HostelDbContext _context;

    public RoomService(HostelDbContext context)
    {
        _context = context;
    }

    public async Task<List<RoomResponseDto>> GetAllRoomsAsync(int? blockId = null)
    {
        var query = _context.Rooms
            .Include(r => r.Block)
                .ThenInclude(b => b.Hostel)
            .Include(r => r.RoomType)
            .Include(r => r.RoomAssignments.Where(ra => ra.EndDate == null))
            .AsQueryable();

        if (blockId.HasValue)
        {
            query = query.Where(r => r.BlockId == blockId.Value);
        }

        var rooms = await query.ToListAsync();

        return rooms.Select(r => new RoomResponseDto
        {
            RoomId = r.RoomId,
            BlockId = r.BlockId,
            BlockName = r.Block.BlockName,
            HostelName = r.Block.Hostel.HostelName,
            RoomTypeId = r.RoomTypeId,
            RoomTypeName = r.RoomType.TypeName,
            RoomNumber = r.RoomNumber,
            Capacity = r.Capacity,
            Status = r.Status,
            OccupiedCount = r.RoomAssignments.Count(ra => ra.EndDate == null)
        }).ToList();
    }

    public async Task<RoomResponseDto?> GetRoomByIdAsync(int roomId)
    {
        var room = await _context.Rooms
            .Include(r => r.Block)
                .ThenInclude(b => b.Hostel)
            .Include(r => r.RoomType)
            .Include(r => r.RoomAssignments.Where(ra => ra.EndDate == null))
            .FirstOrDefaultAsync(r => r.RoomId == roomId);

        if (room == null)
            return null;

        return new RoomResponseDto
        {
            RoomId = room.RoomId,
            BlockId = room.BlockId,
            BlockName = room.Block.BlockName,
            HostelName = room.Block.Hostel.HostelName,
            RoomTypeId = room.RoomTypeId,
            RoomTypeName = room.RoomType.TypeName,
            RoomNumber = room.RoomNumber,
            Capacity = room.Capacity,
            Status = room.Status,
            OccupiedCount = room.RoomAssignments.Count(ra => ra.EndDate == null)
        };
    }

    public async Task<RoomResponseDto> CreateRoomAsync(RoomRequestDto request)
    {
        var block = await _context.Blocks
            .Include(b => b.Hostel)
            .FirstOrDefaultAsync(b => b.BlockId == request.BlockId);

        if (block == null)
        {
            throw new InvalidOperationException("Block not found");
        }

        var roomType = await _context.RoomTypes.FindAsync(request.RoomTypeId);
        if (roomType == null)
        {
            throw new InvalidOperationException("Room type not found");
        }

        // BR-05: Room number unique within block
        var existingRoom = await _context.Rooms
            .FirstOrDefaultAsync(r => r.BlockId == request.BlockId && r.RoomNumber == request.RoomNumber);

        if (existingRoom != null)
        {
            throw new InvalidOperationException("Room number already exists in this block");
        }

        var room = new Room
        {
            BlockId = request.BlockId,
            RoomTypeId = request.RoomTypeId,
            RoomNumber = request.RoomNumber,
            Capacity = request.Capacity,
            Status = request.Status
        };

        _context.Rooms.Add(room);
        await _context.SaveChangesAsync();

        return new RoomResponseDto
        {
            RoomId = room.RoomId,
            BlockId = room.BlockId,
            BlockName = block.BlockName,
            HostelName = block.Hostel.HostelName,
            RoomTypeId = room.RoomTypeId,
            RoomTypeName = roomType.TypeName,
            RoomNumber = room.RoomNumber,
            Capacity = room.Capacity,
            Status = room.Status,
            OccupiedCount = 0
        };
    }

    public async Task<RoomResponseDto?> UpdateRoomAsync(int roomId, RoomRequestDto request)
    {
        var room = await _context.Rooms
            .Include(r => r.Block)
                .ThenInclude(b => b.Hostel)
            .Include(r => r.RoomType)
            .Include(r => r.RoomAssignments.Where(ra => ra.EndDate == null))
            .FirstOrDefaultAsync(r => r.RoomId == roomId);

        if (room == null)
            return null;

        var block = await _context.Blocks
            .Include(b => b.Hostel)
            .FirstOrDefaultAsync(b => b.BlockId == request.BlockId);

        if (block == null)
        {
            throw new InvalidOperationException("Block not found");
        }

        var roomType = await _context.RoomTypes.FindAsync(request.RoomTypeId);
        if (roomType == null)
        {
            throw new InvalidOperationException("Room type not found");
        }

        // BR-05: Room number unique within block
        var duplicate = await _context.Rooms
            .FirstOrDefaultAsync(r => r.BlockId == request.BlockId && 
                                     r.RoomNumber == request.RoomNumber && 
                                     r.RoomId != roomId);

        if (duplicate != null)
        {
            throw new InvalidOperationException("Room number already exists in this block");
        }

        // Check if reducing capacity below current occupancy
        var occupiedCount = room.RoomAssignments.Count(ra => ra.EndDate == null);
        if (request.Capacity < occupiedCount)
        {
            throw new InvalidOperationException($"Cannot reduce capacity below current occupancy ({occupiedCount})");
        }

        room.BlockId = request.BlockId;
        room.RoomTypeId = request.RoomTypeId;
        room.RoomNumber = request.RoomNumber;
        room.Capacity = request.Capacity;
        room.Status = request.Status;

        await _context.SaveChangesAsync();

        return new RoomResponseDto
        {
            RoomId = room.RoomId,
            BlockId = room.BlockId,
            BlockName = block.BlockName,
            HostelName = block.Hostel.HostelName,
            RoomTypeId = room.RoomTypeId,
            RoomTypeName = roomType.TypeName,
            RoomNumber = room.RoomNumber,
            Capacity = room.Capacity,
            Status = room.Status,
            OccupiedCount = occupiedCount
        };
    }

    public async Task<RoomResponseDto?> UpdateRoomStatusAsync(int roomId, string status)
    {
        var room = await _context.Rooms
            .Include(r => r.Block)
                .ThenInclude(b => b.Hostel)
            .Include(r => r.RoomType)
            .Include(r => r.RoomAssignments.Where(ra => ra.EndDate == null))
            .FirstOrDefaultAsync(r => r.RoomId == roomId);

        if (room == null)
            return null;

        room.Status = status;
        await _context.SaveChangesAsync();

        return new RoomResponseDto
        {
            RoomId = room.RoomId,
            BlockId = room.BlockId,
            BlockName = room.Block.BlockName,
            HostelName = room.Block.Hostel.HostelName,
            RoomTypeId = room.RoomTypeId,
            RoomTypeName = room.RoomType.TypeName,
            RoomNumber = room.RoomNumber,
            Capacity = room.Capacity,
            Status = room.Status,
            OccupiedCount = room.RoomAssignments.Count(ra => ra.EndDate == null)
        };
    }
}
