using Microsoft.EntityFrameworkCore;
using HostelManagementSystem.Data;
using HostelManagementSystem.DTOs.Applications;
using HostelManagementSystem.Models;
using HostelManagementSystem.Services.Interfaces;

namespace HostelManagementSystem.Services;

// Manages student hostel applications and approvals
public class ApplicationService : IApplicationService
{
    private readonly HostelDbContext _context;

    public ApplicationService(HostelDbContext context)
    {
        _context = context;
    }

    public async Task<ApplicationResponseDto> SubmitApplicationAsync(int userId, SubmitApplicationRequestDto request)
    {
        var student = await _context.Students
            .Include(s => s.User)
            .FirstOrDefaultAsync(s => s.UserId == userId);

        if (student == null)
        {
            throw new InvalidOperationException("Student record not found");
        }

        // BR-03: Check for pending application
        var hasPendingApplication = await _context.Applications
            .AnyAsync(a => a.StudentId == student.StudentId && a.Status == "Pending");

        if (hasPendingApplication)
        {
            throw new InvalidOperationException("You already have a pending application");
        }

        // BR-03: Check for active allocation
        var hasActiveAllocation = await _context.Allocations
            .Include(a => a.Application)
            .AnyAsync(a => a.Application.StudentId == student.StudentId && a.CheckOutDate == null);

        if (hasActiveAllocation)
        {
            throw new InvalidOperationException("You already have an active allocation");
        }

        var application = new Application
        {
            StudentId = student.StudentId,
            Remarks = request.Remarks,
            SubmittedAt = DateTime.UtcNow,
            Status = "Pending"
        };

        _context.Applications.Add(application);
        await _context.SaveChangesAsync();

        return MapToResponseDto(application, student);
    }

    public async Task<List<ApplicationResponseDto>> GetAllApplicationsAsync(string? status = null)
    {
        var query = _context.Applications
            .Include(a => a.Student)
                .ThenInclude(s => s.User)
            .Include(a => a.DecidedByUser)
            .AsQueryable();

        if (!string.IsNullOrEmpty(status))
        {
            query = query.Where(a => a.Status == status);
        }

        var applications = await query
            .OrderByDescending(a => a.SubmittedAt)
            .ToListAsync();

        return applications.Select(a => MapToResponseDto(a, a.Student)).ToList();
    }

    public async Task<List<ApplicationResponseDto>> GetMyApplicationsAsync(int userId)
    {
        var student = await _context.Students
            .FirstOrDefaultAsync(s => s.UserId == userId);

        if (student == null)
        {
            throw new InvalidOperationException("Student record not found");
        }

        var applications = await _context.Applications
            .Include(a => a.Student)
                .ThenInclude(s => s.User)
            .Include(a => a.DecidedByUser)
            .Where(a => a.StudentId == student.StudentId)
            .OrderByDescending(a => a.SubmittedAt)
            .ToListAsync();

        return applications.Select(a => MapToResponseDto(a, a.Student)).ToList();
    }

    public async Task<ApplicationResponseDto?> GetApplicationByIdAsync(int applicationId)
    {
        var application = await _context.Applications
            .Include(a => a.Student)
                .ThenInclude(s => s.User)
            .Include(a => a.DecidedByUser)
            .FirstOrDefaultAsync(a => a.ApplicationId == applicationId);

        if (application == null)
            return null;

        return MapToResponseDto(application, application.Student);
    }

    public async Task<ApplicationResponseDto?> ApproveApplicationAsync(int applicationId, int decidedByUserId)
    {
        var application = await _context.Applications
            .Include(a => a.Student)
                .ThenInclude(s => s.User)
            .Include(a => a.DecidedByUser)
            .FirstOrDefaultAsync(a => a.ApplicationId == applicationId);

        if (application == null)
            return null;

        if (application.Status != "Pending")
        {
            throw new InvalidOperationException($"Cannot approve application with status '{application.Status}'");
        }

        application.Status = "Approved";
        application.DecidedBy = decidedByUserId;
        application.DecidedAt = DateTime.UtcNow;
        application.RejectionReason = null;

        await _context.SaveChangesAsync();

        await _context.Entry(application).Reference(a => a.DecidedByUser).LoadAsync();

        return MapToResponseDto(application, application.Student);
    }

    public async Task<ApplicationResponseDto?> RejectApplicationAsync(int applicationId, int decidedByUserId, RejectApplicationRequestDto request)
    {
        var application = await _context.Applications
            .Include(a => a.Student)
                .ThenInclude(s => s.User)
            .Include(a => a.DecidedByUser)
            .FirstOrDefaultAsync(a => a.ApplicationId == applicationId);

        if (application == null)
            return null;

        if (application.Status != "Pending")
        {
            throw new InvalidOperationException($"Cannot reject application with status '{application.Status}'");
        }

        // BR-04: Rejection must include a reason
        application.Status = "Rejected";
        application.DecidedBy = decidedByUserId;
        application.DecidedAt = DateTime.UtcNow;
        application.RejectionReason = request.RejectionReason;

        await _context.SaveChangesAsync();

        await _context.Entry(application).Reference(a => a.DecidedByUser).LoadAsync();

        return MapToResponseDto(application, application.Student);
    }

    private ApplicationResponseDto MapToResponseDto(Application application, Student student)
    {
        return new ApplicationResponseDto
        {
            ApplicationId = application.ApplicationId,
            StudentId = application.StudentId,
            StudentNo = student.StudentNo,
            StudentName = student.User.FullName,
            Department = student.Department,
            YearOfStudy = student.YearOfStudy,
            Remarks = application.Remarks,
            SubmittedAt = application.SubmittedAt,
            Status = application.Status,
            DecidedBy = application.DecidedBy,
            DecidedByName = application.DecidedByUser?.FullName,
            DecidedAt = application.DecidedAt,
            RejectionReason = application.RejectionReason
        };
    }
}
