namespace HostelManagementSystem.DTOs.Blocks;

public class BlockResponseDto
{
    public int BlockId { get; set; }
    public int HostelId { get; set; }
    public string HostelName { get; set; } = string.Empty;
    public string BlockName { get; set; } = string.Empty;
    public int RoomCount { get; set; }
}
