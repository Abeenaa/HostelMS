using System.ComponentModel.DataAnnotations;

namespace HostelManagementSystem.DTOs.Hostels;

public class HostelRequestDto
{
    [Required(ErrorMessage = "Hostel name is required")]
    [StringLength(100, ErrorMessage = "Hostel name cannot exceed 100 characters")]
    public string HostelName { get; set; } = string.Empty;
    
    [StringLength(200, ErrorMessage = "Address cannot exceed 200 characters")]
    public string? Address { get; set; }
}
