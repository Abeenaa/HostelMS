using System.ComponentModel.DataAnnotations;

namespace HostelManagementSystem.DTOs.Applications;

public class SubmitApplicationRequestDto
{
    [StringLength(500, ErrorMessage = "Remarks cannot exceed 500 characters")]
    public string? Remarks { get; set; }
}
