namespace HostelManagementSystem.Models;

// Student-specific details linked to AppUser
public class Student
{
    public int StudentId { get; set; }
    
    public int UserId { get; set; }
    
    public string StudentNo { get; set; } = string.Empty;
    
    public string? Department { get; set; }
    
    public byte? YearOfStudy { get; set; }
    
    public string? EmergencyContact { get; set; }
    
    // Navigation properties
    public virtual AppUser User { get; set; } = null!;
    public virtual ICollection<Application> Applications { get; set; } = new List<Application>();
    public virtual ICollection<VisitorLog> VisitorLogs { get; set; } = new List<VisitorLog>();
}
