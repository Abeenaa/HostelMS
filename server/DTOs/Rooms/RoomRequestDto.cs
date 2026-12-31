using System.ComponentModel.DataAnnotations;

namespace HostelManagementSystem.DTOs.Rooms;

public class RoomRequestDto
{
    [Required(ErrorMessage = "Block ID is required")]
    public int BlockId { get; set; }
    
    [Required(ErrorMessage = "Room type ID is required")]
    public int RoomTypeId { get; set; }
    
    [Required(ErrorMessage = "Room number is required")]
    [StringLength(10, ErrorMessage = "Room number cannot exceed 10 characters")]
    public string RoomNumber { get; set; } = string.Empty;
    
    [Required(ErrorMessage = "Capacity is required")]
    [Range(1, int.MaxValue, ErrorMessage = "Capacity must be at least 1")]
    public int Capacity { get; set; }
    
    [RegularExpression("^(Available|Full|UnderMaintenance)$", 
        ErrorMessage = "Status must be Available, Full, or UnderMaintenance")]
    public string Status { get; set; } = "Available";
}
