namespace HostelManagementSystem.Models;

// Login account for all system users (Administrator, Warden, Student)
public class AppUser
{
    public int UserId { get; set; }
    
    public string Username { get; set; } = string.Empty;
    
    public string PasswordHash { get; set; } = string.Empty;
    
    public string FullName { get; set; } = string.Empty;
    
    public string Role { get; set; } = string.Empty; // Administrator, Warden, Student
    
    public string? Phone { get; set; }
    
    public string? Email { get; set; }
    
    public bool IsActive { get; set; } = true;
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    // Navigation properties
    public virtual Student? Student { get; set; }
    public virtual ICollection<Application> DecidedApplications { get; set; } = new List<Application>();
    public virtual ICollection<RoomAssignment> RoomAssignments { get; set; } = new List<RoomAssignment>();
    public virtual ICollection<Payment> RecordedPayments { get; set; } = new List<Payment>();
    public virtual ICollection<MaintenanceRequest> UpdatedMaintenanceRequests { get; set; } = new List<MaintenanceRequest>();
    public virtual ICollection<VisitorLog> RecordedVisits { get; set; } = new List<VisitorLog>();
    public virtual ICollection<Announcement> PostedAnnouncements { get; set; } = new List<Announcement>();
}
