namespace HostelManagementSystem.Models;

// Notice posted to students
public class Announcement
{
    public int AnnouncementId { get; set; }
    
    public string Title { get; set; } = string.Empty;
    
    public string Message { get; set; } = string.Empty;
    
    public DateTime PublishedAt { get; set; } = DateTime.UtcNow;
    
    public int PostedBy { get; set; }
    
    // Navigation properties
    public virtual AppUser PostedByUser { get; set; } = null!;
}
