namespace HostelManagementSystem.Models;

// Tracks which room an allocation occupies over time
public class RoomAssignment
{
    public int AssignmentId { get; set; }
    
    public int AllocationId { get; set; }
    
    public int RoomId { get; set; }
    
    public DateTime StartDate { get; set; }
    
    public DateTime? EndDate { get; set; }
    
    public int AssignedBy { get; set; }
    
    // Navigation properties
    public virtual Allocation Allocation { get; set; } = null!;
    public virtual Room Room { get; set; } = null!;
    public virtual AppUser AssignedByUser { get; set; } = null!;
    public virtual ICollection<MaintenanceRequest> MaintenanceRequests { get; set; } = new List<MaintenanceRequest>();
}
