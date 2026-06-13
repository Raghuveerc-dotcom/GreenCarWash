namespace GreenCarWash.Models.DTOs.Response;

public class ReportSummaryDto
{
    public int TotalBookings { get; set; }
    public int CompletedBookings { get; set; }
    public int CancelledBookings { get; set; }
    public decimal TotalRevenue { get; set; }
    public DateTime FromDate { get; set; }
    public DateTime ToDate { get; set; }
    public List<BookingResponseDto> Bookings { get; set; } = new();
}

public class LeaderboardEntryDto
{
    public int Rank { get; set; }
    public string WasherId { get; set; } = string.Empty;
    public string WasherName { get; set; } = string.Empty;
    public decimal AverageRating { get; set; }
    public int CompletedJobs { get; set; }
}
