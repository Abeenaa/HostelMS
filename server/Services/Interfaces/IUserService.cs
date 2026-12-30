using HostelManagementSystem.DTOs.Users;

namespace HostelManagementSystem.Services.Interfaces;

public interface IUserService
{
    Task<List<UserResponseDto>> GetAllUsersAsync();
    Task<UserResponseDto?> GetUserByIdAsync(int userId);
    Task<UserResponseDto> CreateUserAsync(CreateUserRequestDto request);
    Task<UserResponseDto?> UpdateUserAsync(int userId, UpdateUserRequestDto request);
    Task<bool> DeactivateUserAsync(int userId);
}
