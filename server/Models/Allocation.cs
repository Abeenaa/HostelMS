namespace HostelManagementSystem.Models;

// Approved accommodation for a student's stay
public class Allocation
{
    public int AllocationId { get; set; }
    
    public int ApplicationId { get; set; }
    
    public DateTime AllocatedAt { get; set; } = DateTime.UtcNow;
    
    public DateTime? CheckInDate { get; set; }
    
    public DateTime? CheckOutDate { get; set; }
    
    // Computed property (not stored in database)
    public string Status
    {
        get
        {
            if (CheckOutDate.HasValue)
                return "CheckedOut";
            if (CheckInDate.HasValue)
                return "CheckedIn";
            return "Allocated";
        }
    }
    
    // Navigation properties
    public virtual Application Application { get; set; } = null!;
    public virtual ICollection<RoomAssignment> RoomAssignments { get; set; } = new List<RoomAssignment>();
    public virtual Charge? Charge { get; set; }
}
