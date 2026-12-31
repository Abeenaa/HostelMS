using System.ComponentModel.DataAnnotations;

namespace HostelManagementSystem.DTOs.Applications;

public class RejectApplicationRequestDto
{
    [Required(ErrorMessage = "Rejection reason is required")]
    [StringLength(300, MinimumLength = 5, ErrorMessage = "Rejection reason must be between 5 and 300 characters")]
    public string RejectionReason { get; set; } = string.Empty;
}
