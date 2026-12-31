using HostelManagementSystem.DTOs.Hostels;

namespace HostelManagementSystem.Services.Interfaces;

public interface IHostelService
{
    Task<List<HostelResponseDto>> GetAllHostelsAsync();
    Task<HostelResponseDto?> GetHostelByIdAsync(int hostelId);
    Task<HostelResponseDto> CreateHostelAsync(HostelRequestDto request);
    Task<HostelResponseDto?> UpdateHostelAsync(int hostelId, HostelRequestDto request);
}
