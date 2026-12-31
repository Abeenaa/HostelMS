using Microsoft.EntityFrameworkCore;
using HostelManagementSystem.Data;
using HostelManagementSystem.DTOs.RoomTypes;
using HostelManagementSystem.Models;
using HostelManagementSystem.Services.Interfaces;

namespace HostelManagementSystem.Services;

// Manages room types and their fees
public class RoomTypeService : IRoomTypeService
{
    private readonly HostelDbContext _context;

    public RoomTypeService(HostelDbContext context)
    {
        _context = context;
    }

    public async Task<List<RoomTypeResponseDto>> GetAllRoomTypesAsync()
    {
        var roomTypes = await _context.RoomTypes
            .Include(rt => rt.Rooms)
            .ToListAsync();

        return roomTypes.Select(rt => new RoomTypeResponseDto
        {
            RoomTypeId = rt.RoomTypeId,
            TypeName = rt.TypeName,
            FeeAmount = rt.FeeAmount,
            RoomCount = rt.Rooms.Count
        }).ToList();
    }

    public async Task<RoomTypeResponseDto?> GetRoomTypeByIdAsync(int roomTypeId)
    {
        var roomType = await _context.RoomTypes
            .Include(rt => rt.Rooms)
            .FirstOrDefaultAsync(rt => rt.RoomTypeId == roomTypeId);

        if (roomType == null)
            return null;

        return new RoomTypeResponseDto
        {
            RoomTypeId = roomType.RoomTypeId,
            TypeName = roomType.TypeName,
            FeeAmount = roomType.FeeAmount,
            RoomCount = roomType.Rooms.Count
        };
    }

    public async Task<RoomTypeResponseDto> CreateRoomTypeAsync(RoomTypeRequestDto request)
    {
        var existingRoomType = await _context.RoomTypes
            .FirstOrDefaultAsync(rt => rt.TypeName == request.TypeName);

        if (existingRoomType != null)
        {
            throw new InvalidOperationException("Room type name already exists");
        }

        var roomType = new RoomType
        {
            TypeName = request.TypeName,
            FeeAmount = request.FeeAmount
        };

        _context.RoomTypes.Add(roomType);
        await _context.SaveChangesAsync();

        return new RoomTypeResponseDto
        {
            RoomTypeId = roomType.RoomTypeId,
            TypeName = roomType.TypeName,
            FeeAmount = roomType.FeeAmount,
            RoomCount = 0
        };
    }

    public async Task<RoomTypeResponseDto?> UpdateRoomTypeAsync(int roomTypeId, RoomTypeRequestDto request)
    {
        var roomType = await _context.RoomTypes
            .Include(rt => rt.Rooms)
            .FirstOrDefaultAsync(rt => rt.RoomTypeId == roomTypeId);

        if (roomType == null)
            return null;

        var duplicate = await _context.RoomTypes
            .FirstOrDefaultAsync(rt => rt.TypeName == request.TypeName && rt.RoomTypeId != roomTypeId);

        if (duplicate != null)
        {
            throw new InvalidOperationException("Room type name already exists");
        }

        roomType.TypeName = request.TypeName;
        roomType.FeeAmount = request.FeeAmount;

        await _context.SaveChangesAsync();

        return new RoomTypeResponseDto
        {
            RoomTypeId = roomType.RoomTypeId,
            TypeName = roomType.TypeName,
            FeeAmount = roomType.FeeAmount,
            RoomCount = roomType.Rooms.Count
        };
    }
}
