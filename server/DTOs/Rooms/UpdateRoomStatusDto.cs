using System.ComponentModel.DataAnnotations;

namespace HostelManagementSystem.DTOs.Rooms;

public class UpdateRoomStatusDto
{
    [Required(ErrorMessage = "Status is required")]
    [RegularExpression("^(Available|Full|UnderMaintenance)$", 
        ErrorMessage = "Status must be Available, Full, or UnderMaintenance")]
    public string Status { get; set; } = string.Empty;
}
