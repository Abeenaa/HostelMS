using System.ComponentModel.DataAnnotations;

namespace HostelManagementSystem.DTOs.Users;

public class UpdateUserRequestDto
{
    [Required(ErrorMessage = "Full name is required")]
    [StringLength(100, ErrorMessage = "Full name cannot exceed 100 characters")]
    public string FullName { get; set; } = string.Empty;
    
    [StringLength(20, ErrorMessage = "Phone cannot exceed 20 characters")]
    public string? Phone { get; set; }
    
    [EmailAddress(ErrorMessage = "Invalid email format")]
    [StringLength(150, ErrorMessage = "Email cannot exceed 150 characters")]
    public string? Email { get; set; }
    
    public bool IsActive { get; set; } = true;
    
    // Student-specific fields (only used if user is Student)
    [StringLength(100, ErrorMessage = "Department cannot exceed 100 characters")]
    public string? Department { get; set; }
    
    [Range(1, 7, ErrorMessage = "Year of study must be between 1 and 7")]
    public byte? YearOfStudy { get; set; }
    
    [StringLength(20, ErrorMessage = "Emergency contact cannot exceed 20 characters")]
    public string? EmergencyContact { get; set; }
}
