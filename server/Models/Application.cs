namespace HostelManagementSystem.Models;

// Student request for hostel accommodation
public class Application
{
    public int ApplicationId { get; set; }
    
    public int StudentId { get; set; }
    
    public string? Remarks { get; set; }
    
    public DateTime SubmittedAt { get; set; } = DateTime.UtcNow;
    
    public string Status { get; set; } = "Pending"; // Pending, Approved, Rejected
    
    public int? DecidedBy { get; set; }
    
    public DateTime? DecidedAt { get; set; }
    
    public string? RejectionReason { get; set; }
    
    // Navigation properties
    public virtual Student Student { get; set; } = null!;
    public virtual AppUser? DecidedByUser { get; set; }
    public virtual Allocation? Allocation { get; set; }
}
