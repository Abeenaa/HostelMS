using System.ComponentModel.DataAnnotations;

namespace HostelManagementSystem.DTOs.Blocks;

public class BlockRequestDto
{
    [Required(ErrorMessage = "Hostel ID is required")]
    public int HostelId { get; set; }
    
    [Required(ErrorMessage = "Block name is required")]
    [StringLength(50, ErrorMessage = "Block name cannot exceed 50 characters")]
    public string BlockName { get; set; } = string.Empty;
}
