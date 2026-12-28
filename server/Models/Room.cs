namespace HostelManagementSystem.Models;

// A physical room in a block with capacity and status
public class Room
{
    public int RoomId { get; set; }
    
    public int BlockId { get; set; }
    
    public int RoomTypeId { get; set; }
    
    public string RoomNumber { get; set; } = string.Empty;
    
    public int Capacity { get; set; }
    
    public string Status { get; set; } = "Available"; // Available, Full, UnderMaintenance
    
    // Navigation properties
    public virtual Block Block { get; set; } = null!;
    public virtual RoomType RoomType { get; set; } = null!;
    public virtual ICollection<RoomAssignment> RoomAssignments { get; set; } = new List<RoomAssignment>();
}
