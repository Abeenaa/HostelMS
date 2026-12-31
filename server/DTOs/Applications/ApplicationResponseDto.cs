namespace HostelManagementSystem.DTOs.Applications;

public class ApplicationResponseDto
{
    public int ApplicationId { get; set; }
    public int StudentId { get; set; }
    public string StudentNo { get; set; } = string.Empty;
    public string StudentName { get; set; } = string.Empty;
    public string? Department { get; set; }
    public byte? YearOfStudy { get; set; }
    public string? Remarks { get; set; }
    public DateTime SubmittedAt { get; set; }
    public string Status { get; set; } = string.Empty;
    public int? DecidedBy { get; set; }
    public string? DecidedByName { get; set; }
    public DateTime? DecidedAt { get; set; }
    public string? RejectionReason { get; set; }
}
