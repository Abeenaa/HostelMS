namespace HostelManagementSystem.Models;

// A block/wing within a hostel containing rooms
public class Block
{
    public int BlockId { get; set; }
    
    public int HostelId { get; set; }
    
    public string BlockName { get; set; } = string.Empty;
    
    // Navigation properties
    public virtual Hostel Hostel { get; set; } = null!;
    public virtual ICollection<Room> Rooms { get; set; } = new List<Room>();
}
