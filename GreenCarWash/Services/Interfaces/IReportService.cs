using GreenCarWash.Models.DTOs.Response;

namespace GreenCarWash.Services.Interfaces;

public interface IReportService
{
    Task<ReportSummaryDto> GetStandardReportAsync(DateTime from, DateTime to);
    Task<IEnumerable<LeaderboardEntryDto>> GetLeaderboardAsync(int topN = 10);
    Task<byte[]> ExportReportToExcelAsync(DateTime from, DateTime to);
}
