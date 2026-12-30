namespace HostelManagementSystem.DTOs.Users;

public class UserResponseDto
{
    public int UserId { get; set; }
    public string Username { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    
    // Student-specific fields (populated only if Role = "Student")
    public StudentInfoDto? StudentInfo { get; set; }
}

public class StudentInfoDto
{
    public int StudentId { get; set; }
    public string StudentNo { get; set; } = string.Empty;
    public string? Department { get; set; }
    public byte? YearOfStudy { get; set; }
    public string? EmergencyContact { get; set; }
}
