using GreenCarWash.Models.DTOs.Response;
using GreenCarWash.Services.Interfaces;
using GreenCarWash.Models.Enums;
using GreenCarWash.Repositories.Interfaces;

namespace GreenCarWash.Services;

public class ReportService : IReportService
{
    private readonly IReportRepository _reportRepo;

    public ReportService(IReportRepository reportRepo)
    {
        _reportRepo = reportRepo;
    }

    public async Task<ReportSummaryDto> GetStandardReportAsync(DateTime from, DateTime to)
    {
        var bookings = await _reportRepo.GetBookingsInRangeAsync(from, to);
        var revenue = await _reportRepo.GetTotalRevenueAsync(from, to);
        var bList = bookings.ToList();

        return new ReportSummaryDto
        {
            TotalBookings = bList.Count,
            CompletedBookings = bList.Count(b => b.Status == BookingStatus.Completed),
            CancelledBookings = bList.Count(b => b.Status == BookingStatus.Cancelled),
            TotalRevenue = revenue,
            FromDate = from,
            ToDate = to,
            Bookings = bList.Select(b => new BookingResponseDto
            {
                BookingId = b.BookingId,
                ServiceAddress = b.ServiceAddress,
                Status = b.Status.ToString(),
                BookingType = b.BookingType.ToString(),
                FinalAmount = b.FinalAmount,
                ServicePlanName = b.ServicePlan?.Name ?? "",
                CreatedAt = b.CreatedAt
            }).ToList()
        };
    }

    public async Task<IEnumerable<LeaderboardEntryDto>> GetLeaderboardAsync(int topN = 10)
    {
        var data = await _reportRepo.GetLeaderboardAsync(topN);
        return data.Select((d, i) => new LeaderboardEntryDto
        {
            Rank = i + 1,
            WasherId = d.WasherId,
            WasherName = d.WasherName,
            AverageRating = d.Rating,
            CompletedJobs = d.CompletedJobs
        });
    }

    public async Task<byte[]> ExportReportToExcelAsync(DateTime from, DateTime to)
    {
        // Minimal in-memory CSV export (swap for ClosedXML if Excel .xlsx needed)
        var bookings = await _reportRepo.GetBookingsInRangeAsync(from, to);
        var sb = new System.Text.StringBuilder();
        sb.AppendLine("BookingId,ServiceAddress,Status,FinalAmount,CreatedAt");
        foreach (var b in bookings)
            sb.AppendLine($"{b.BookingId},{b.ServiceAddress},{b.Status},{b.FinalAmount},{b.CreatedAt:yyyy-MM-dd}");
        return System.Text.Encoding.UTF8.GetBytes(sb.ToString());
    }
}
