namespace HostelManagementSystem.DTOs.Rooms;

public class RoomResponseDto
{
    public int RoomId { get; set; }
    public int BlockId { get; set; }
    public string BlockName { get; set; } = string.Empty;
    public string HostelName { get; set; } = string.Empty;
    public int RoomTypeId { get; set; }
    public string RoomTypeName { get; set; } = string.Empty;
    public string RoomNumber { get; set; } = string.Empty;
    public int Capacity { get; set; }
    public string Status { get; set; } = string.Empty;
    public int OccupiedCount { get; set; }
}
