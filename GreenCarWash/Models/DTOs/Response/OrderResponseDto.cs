namespace GreenCarWash.Models.DTOs.Response;

public class OrderResponseDto
{
    public int OrderId { get; set; }
    public int BookingId { get; set; }
    public string Status { get; set; } = string.Empty;
    public string? AssignedWasherId { get; set; }
    public string? AssignedWasherName { get; set; }
    public DateTime? StartedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public string? AdminNotes { get; set; }
    public BookingResponseDto Booking { get; set; } = null!;
}
