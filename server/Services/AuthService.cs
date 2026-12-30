using Microsoft.EntityFrameworkCore;
using HostelManagementSystem.Data;
using HostelManagementSystem.DTOs.Auth;
using HostelManagementSystem.Helpers;
using HostelManagementSystem.Services.Interfaces;

namespace HostelManagementSystem.Services;

// Handles authentication logic including login and password management
public class AuthService : IAuthService
{
    private readonly HostelDbContext _context;
    private readonly JwtHelper _jwtHelper;
    private readonly int _tokenExpirationHours;

    public AuthService(HostelDbContext context, JwtHelper jwtHelper, IConfiguration configuration)
    {
        _context = context;
        _jwtHelper = jwtHelper;
        _tokenExpirationHours = int.Parse(configuration["JwtSettings:ExpirationHours"] ?? "24");
    }

    public async Task<LoginResponseDto?> LoginAsync(LoginRequestDto request)
    {
        var user = await _context.AppUsers
            .FirstOrDefaultAsync(u => u.Username == request.Username);

        if (user == null)
        {
            return null;
        }

        if (!user.IsActive)
        {
            return null;
        }

        if (!PasswordHelper.VerifyPassword(request.Password, user.PasswordHash))
        {
            return null;
        }

        var token = _jwtHelper.GenerateToken(user.UserId, user.Username, user.Role);
        var expiresAt = DateTime.UtcNow.AddHours(_tokenExpirationHours);

        return new LoginResponseDto
        {
            Token = token,
            UserId = user.UserId,
            Username = user.Username,
            FullName = user.FullName,
            Role = user.Role,
            ExpiresAt = expiresAt
        };
    }

    public async Task<ChangePasswordResponseDto> ChangePasswordAsync(int userId, ChangePasswordRequestDto request)
    {
        var user = await _context.AppUsers.FindAsync(userId);

        if (user == null)
        {
            return new ChangePasswordResponseDto
            {
                Success = false,
                Message = "User not found"
            };
        }

        if (!PasswordHelper.VerifyPassword(request.CurrentPassword, user.PasswordHash))
        {
            return new ChangePasswordResponseDto
            {
                Success = false,
                Message = "Current password is incorrect"
            };
        }

        user.PasswordHash = PasswordHelper.HashPassword(request.NewPassword);
        await _context.SaveChangesAsync();

        return new ChangePasswordResponseDto
        {
            Success = true,
            Message = "Password changed successfully"
        };
    }
}
