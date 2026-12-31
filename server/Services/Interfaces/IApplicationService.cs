using HostelManagementSystem.DTOs.Applications;

namespace HostelManagementSystem.Services.Interfaces;

public interface IApplicationService
{
    Task<ApplicationResponseDto> SubmitApplicationAsync(int userId, SubmitApplicationRequestDto request);
    Task<List<ApplicationResponseDto>> GetAllApplicationsAsync(string? status = null);
    Task<List<ApplicationResponseDto>> GetMyApplicationsAsync(int userId);
    Task<ApplicationResponseDto?> GetApplicationByIdAsync(int applicationId);
    Task<ApplicationResponseDto?> ApproveApplicationAsync(int applicationId, int decidedByUserId);
    Task<ApplicationResponseDto?> RejectApplicationAsync(int applicationId, int decidedByUserId, RejectApplicationRequestDto request);
}
