namespace HostelManagementSystem.Models;

// Maintenance issue reported by a resident
public class MaintenanceRequest
{
    public int RequestId { get; set; }
    
    public int AssignmentId { get; set; }
    
    public string Category { get; set; } = string.Empty; // Electrical, Plumbing, Furniture, Other
    
    public string Description { get; set; } = string.Empty;
    
    public string Status { get; set; } = "Pending"; // Pending, InProgress, Resolved
    
    public DateTime SubmittedAt { get; set; } = DateTime.UtcNow;
    
    public DateTime? StatusUpdatedAt { get; set; }
    
    public int? UpdatedBy { get; set; }
    
    // Navigation properties
    public virtual RoomAssignment Assignment { get; set; } = null!;
    public virtual AppUser? UpdatedByUser { get; set; }
}
