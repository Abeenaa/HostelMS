using HostelManagementSystem.DTOs.RoomTypes;

namespace HostelManagementSystem.Services.Interfaces;

public interface IRoomTypeService
{
    Task<List<RoomTypeResponseDto>> GetAllRoomTypesAsync();
    Task<RoomTypeResponseDto?> GetRoomTypeByIdAsync(int roomTypeId);
    Task<RoomTypeResponseDto> CreateRoomTypeAsync(RoomTypeRequestDto request);
    Task<RoomTypeResponseDto?> UpdateRoomTypeAsync(int roomTypeId, RoomTypeRequestDto request);
}
