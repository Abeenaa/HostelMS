using System.ComponentModel.DataAnnotations;

namespace HostelManagementSystem.DTOs.Users;

public class CreateUserRequestDto
{
    [Required(ErrorMessage = "Username is required")]
    [StringLength(50, ErrorMessage = "Username cannot exceed 50 characters")]
    public string Username { get; set; } = string.Empty;
    
    [Required(ErrorMessage = "Password is required")]
    [StringLength(100, MinimumLength = 8, ErrorMessage = "Password must be at least 8 characters")]
    [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d).+$", 
        ErrorMessage = "Password must contain at least one uppercase letter, one lowercase letter, and one number")]
    public string Password { get; set; } = string.Empty;
    
    [Required(ErrorMessage = "Full name is required")]
    [StringLength(100, ErrorMessage = "Full name cannot exceed 100 characters")]
    public string FullName { get; set; } = string.Empty;
    
    [Required(ErrorMessage = "Role is required")]
    [RegularExpression("^(Administrator|Warden|Student)$", ErrorMessage = "Role must be Administrator, Warden, or Student")]
    public string Role { get; set; } = string.Empty;
    
    [StringLength(20, ErrorMessage = "Phone cannot exceed 20 characters")]
    public string? Phone { get; set; }
    
    [EmailAddress(ErrorMessage = "Invalid email format")]
    [StringLength(150, ErrorMessage = "Email cannot exceed 150 characters")]
    public string? Email { get; set; }
    
    // Student-specific fields (only used if Role = "Student")
    [StringLength(20, ErrorMessage = "Student number cannot exceed 20 characters")]
    public string? StudentNo { get; set; }
    
    [StringLength(100, ErrorMessage = "Department cannot exceed 100 characters")]
    public string? Department { get; set; }
    
    [Range(1, 7, ErrorMessage = "Year of study must be between 1 and 7")]
    public byte? YearOfStudy { get; set; }
    
    [StringLength(20, ErrorMessage = "Emergency contact cannot exceed 20 characters")]
    public string? EmergencyContact { get; set; }
}
