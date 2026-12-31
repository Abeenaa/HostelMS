namespace HostelManagementSystem.DTOs.Hostels;

public class HostelResponseDto
{
    public int HostelId { get; set; }
    public string HostelName { get; set; } = string.Empty;
    public string? Address { get; set; }
    public int BlockCount { get; set; }
    public int TotalRooms { get; set; }
}
