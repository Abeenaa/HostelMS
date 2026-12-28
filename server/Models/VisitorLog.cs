namespace HostelManagementSystem.Models;

// Record of visitor entry and exit
public class VisitorLog
{
    public int VisitId { get; set; }
    
    public int StudentId { get; set; }
    
    public string VisitorName { get; set; } = string.Empty;
    
    public string? VisitorPhone { get; set; }
    
    public DateTime EntryTime { get; set; } = DateTime.UtcNow;
    
    public DateTime? ExitTime { get; set; }
    
    public int RecordedBy { get; set; }
    
    // Navigation properties
    public virtual Student Student { get; set; } = null!;
    public virtual AppUser RecordedByUser { get; set; } = null!;
}
