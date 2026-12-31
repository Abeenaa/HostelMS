using HostelManagementSystem.DTOs.Rooms;

namespace HostelManagementSystem.Services.Interfaces;

public interface IRoomService
{
    Task<List<RoomResponseDto>> GetAllRoomsAsync(int? blockId = null);
    Task<RoomResponseDto?> GetRoomByIdAsync(int roomId);
    Task<RoomResponseDto> CreateRoomAsync(RoomRequestDto request);
    Task<RoomResponseDto?> UpdateRoomAsync(int roomId, RoomRequestDto request);
    Task<RoomResponseDto?> UpdateRoomStatusAsync(int roomId, string status);
}
