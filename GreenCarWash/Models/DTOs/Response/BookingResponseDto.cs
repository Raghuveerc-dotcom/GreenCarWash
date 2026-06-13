namespace GreenCarWash.Models.DTOs.Response;

public class BookingResponseDto
{
    public int BookingId { get; set; }
    public string Status { get; set; } = string.Empty;
    public string BookingType { get; set; } = string.Empty;
    public string ServiceAddress { get; set; } = string.Empty;
    public string ServicePlanName { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal FinalAmount { get; set; }
    public List<string> AddOnNames { get; set; } = new();
    public string? WasherName { get; set; }   // null until assigned
    public string? WasherPhone { get; set; }
    public DateTime? ScheduledAt { get; set; }
    public string? CustomerNotes { get; set; }
    public DateTime CreatedAt { get; set; }
}
