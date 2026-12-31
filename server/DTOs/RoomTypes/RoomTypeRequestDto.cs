using System.ComponentModel.DataAnnotations;

namespace HostelManagementSystem.DTOs.RoomTypes;

public class RoomTypeRequestDto
{
    [Required(ErrorMessage = "Type name is required")]
    [StringLength(50, ErrorMessage = "Type name cannot exceed 50 characters")]
    public string TypeName { get; set; } = string.Empty;
    
    [Required(ErrorMessage = "Fee amount is required")]
    [Range(0.01, double.MaxValue, ErrorMessage = "Fee amount must be greater than 0")]
    public decimal FeeAmount { get; set; }
}
