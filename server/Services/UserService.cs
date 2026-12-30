using Microsoft.EntityFrameworkCore;
using HostelManagementSystem.Data;
using HostelManagementSystem.DTOs.Users;
using HostelManagementSystem.Helpers;
using HostelManagementSystem.Models;
using HostelManagementSystem.Services.Interfaces;

namespace HostelManagementSystem.Services;

// Handles user account management (create, update, deactivate)
public class UserService : IUserService
{
    private readonly HostelDbContext _context;

    public UserService(HostelDbContext context)
    {
        _context = context;
    }

    public async Task<List<UserResponseDto>> GetAllUsersAsync()
    {
        var users = await _context.AppUsers
            .Include(u => u.Student)
            .OrderByDescending(u => u.CreatedAt)
            .ToListAsync();

        return users.Select(u => MapToResponseDto(u)).ToList();
    }

    public async Task<UserResponseDto?> GetUserByIdAsync(int userId)
    {
        var user = await _context.AppUsers
            .Include(u => u.Student)
            .FirstOrDefaultAsync(u => u.UserId == userId);

        return user == null ? null : MapToResponseDto(user);
    }

    public async Task<UserResponseDto> CreateUserAsync(CreateUserRequestDto request)
    {
        // Check if username already exists (BR-11)
        var existingUser = await _context.AppUsers
            .FirstOrDefaultAsync(u => u.Username == request.Username);

        if (existingUser != null)
        {
            throw new InvalidOperationException("Username already exists");
        }

        // Create AppUser
        var user = new AppUser
        {
            Username = request.Username,
            PasswordHash = PasswordHelper.HashPassword(request.Password),
            FullName = request.FullName,
            Role = request.Role,
            Phone = request.Phone,
            Email = request.Email,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        _context.AppUsers.Add(user);
        await _context.SaveChangesAsync();

        // If role is Student, create Student record
        if (request.Role == "Student")
        {
            if (string.IsNullOrWhiteSpace(request.StudentNo))
            {
                throw new InvalidOperationException("Student number is required for Student role");
            }

            // Check if student number already exists
            var existingStudent = await _context.Students
                .FirstOrDefaultAsync(s => s.StudentNo == request.StudentNo);

            if (existingStudent != null)
            {
                throw new InvalidOperationException("Student number already exists");
            }

            var student = new Student
            {
                UserId = user.UserId,
                StudentNo = request.StudentNo,
                Department = request.Department,
                YearOfStudy = request.YearOfStudy,
                EmergencyContact = request.EmergencyContact
            };

            _context.Students.Add(student);
            await _context.SaveChangesAsync();

            user.Student = student;
        }

        return MapToResponseDto(user);
    }

    public async Task<UserResponseDto?> UpdateUserAsync(int userId, UpdateUserRequestDto request)
    {
        var user = await _context.AppUsers
            .Include(u => u.Student)
            .FirstOrDefaultAsync(u => u.UserId == userId);

        if (user == null)
        {
            return null;
        }

        user.FullName = request.FullName;
        user.Phone = request.Phone;
        user.Email = request.Email;
        user.IsActive = request.IsActive;

        // Update Student info if user is a Student
        if (user.Role == "Student" && user.Student != null)
        {
            user.Student.Department = request.Department;
            user.Student.YearOfStudy = request.YearOfStudy;
            user.Student.EmergencyContact = request.EmergencyContact;
        }

        await _context.SaveChangesAsync();

        return MapToResponseDto(user);
    }

    public async Task<bool> DeactivateUserAsync(int userId)
    {
        var user = await _context.AppUsers.FindAsync(userId);

        if (user == null)
        {
            return false;
        }

        user.IsActive = false;
        await _context.SaveChangesAsync();

        return true;
    }

    private UserResponseDto MapToResponseDto(AppUser user)
    {
        var dto = new UserResponseDto
        {
            UserId = user.UserId,
            Username = user.Username,
            FullName = user.FullName,
            Role = user.Role,
            Phone = user.Phone,
            Email = user.Email,
            IsActive = user.IsActive,
            CreatedAt = user.CreatedAt
        };

        if (user.Student != null)
        {
            dto.StudentInfo = new StudentInfoDto
            {
                StudentId = user.Student.StudentId,
                StudentNo = user.Student.StudentNo,
                Department = user.Student.Department,
                YearOfStudy = user.Student.YearOfStudy,
                EmergencyContact = user.Student.EmergencyContact
            };
        }

        return dto;
    }
}
