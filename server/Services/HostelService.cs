using Microsoft.EntityFrameworkCore;
using HostelManagementSystem.Data;
using HostelManagementSystem.DTOs.Hostels;
using HostelManagementSystem.Models;
using HostelManagementSystem.Services.Interfaces;

namespace HostelManagementSystem.Services;

// Manages hostel buildings
public class HostelService : IHostelService
{
    private readonly HostelDbContext _context;

    public HostelService(HostelDbContext context)
    {
        _context = context;
    }

    public async Task<List<HostelResponseDto>> GetAllHostelsAsync()
    {
        var hostels = await _context.Hostels
            .Include(h => h.Blocks)
                .ThenInclude(b => b.Rooms)
            .ToListAsync();

        return hostels.Select(h => new HostelResponseDto
        {
            HostelId = h.HostelId,
            HostelName = h.HostelName,
            Address = h.Address,
            BlockCount = h.Blocks.Count,
            TotalRooms = h.Blocks.Sum(b => b.Rooms.Count)
        }).ToList();
    }

    public async Task<HostelResponseDto?> GetHostelByIdAsync(int hostelId)
    {
        var hostel = await _context.Hostels
            .Include(h => h.Blocks)
                .ThenInclude(b => b.Rooms)
            .FirstOrDefaultAsync(h => h.HostelId == hostelId);

        if (hostel == null)
            return null;

        return new HostelResponseDto
        {
            HostelId = hostel.HostelId,
            HostelName = hostel.HostelName,
            Address = hostel.Address,
            BlockCount = hostel.Blocks.Count,
            TotalRooms = hostel.Blocks.Sum(b => b.Rooms.Count)
        };
    }

    public async Task<HostelResponseDto> CreateHostelAsync(HostelRequestDto request)
    {
        var existingHostel = await _context.Hostels
            .FirstOrDefaultAsync(h => h.HostelName == request.HostelName);

        if (existingHostel != null)
        {
            throw new InvalidOperationException("Hostel name already exists");
        }

        var hostel = new Hostel
        {
            HostelName = request.HostelName,
            Address = request.Address
        };

        _context.Hostels.Add(hostel);
        await _context.SaveChangesAsync();

        return new HostelResponseDto
        {
            HostelId = hostel.HostelId,
            HostelName = hostel.HostelName,
            Address = hostel.Address,
            BlockCount = 0,
            TotalRooms = 0
        };
    }

    public async Task<HostelResponseDto?> UpdateHostelAsync(int hostelId, HostelRequestDto request)
    {
        var hostel = await _context.Hostels
            .Include(h => h.Blocks)
                .ThenInclude(b => b.Rooms)
            .FirstOrDefaultAsync(h => h.HostelId == hostelId);

        if (hostel == null)
            return null;

        var duplicate = await _context.Hostels
            .FirstOrDefaultAsync(h => h.HostelName == request.HostelName && h.HostelId != hostelId);

        if (duplicate != null)
        {
            throw new InvalidOperationException("Hostel name already exists");
        }

        hostel.HostelName = request.HostelName;
        hostel.Address = request.Address;

        await _context.SaveChangesAsync();

        return new HostelResponseDto
        {
            HostelId = hostel.HostelId,
            HostelName = hostel.HostelName,
            Address = hostel.Address,
            BlockCount = hostel.Blocks.Count,
            TotalRooms = hostel.Blocks.Sum(b => b.Rooms.Count)
        };
    }
}
