namespace HostelManagementSystem.DTOs.RoomTypes;

public class RoomTypeResponseDto
{
    public int RoomTypeId { get; set; }
    public string TypeName { get; set; } = string.Empty;
    public decimal? FeeAmount { get; set; }
    public int RoomCount { get; set; }
}
