namespace HostelManagementSystem.Models;

// Room category that determines capacity and fee
public class RoomType
{
    public int RoomTypeId { get; set; }
    
    public string TypeName { get; set; } = string.Empty;
    
    public decimal? FeeAmount { get; set; }
    
    // Navigation properties
    public virtual ICollection<Room> Rooms { get; set; } = new List<Room>();
}
