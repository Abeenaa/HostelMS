namespace HostelManagementSystem.Models;

// A hostel building with multiple blocks
public class Hostel
{
    public int HostelId { get; set; }
    
    public string HostelName { get; set; } = string.Empty;
    
    public string? Address { get; set; }
    
    // Navigation properties
    public virtual ICollection<Block> Blocks { get; set; } = new List<Block>();
}
