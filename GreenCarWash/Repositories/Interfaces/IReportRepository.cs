using GreenCarWash.Models.Entities;

namespace GreenCarWash.Repositories.Interfaces;

public interface IReportRepository
{
    Task<IEnumerable<Booking>> GetBookingsInRangeAsync(DateTime from, DateTime to);
    Task<decimal> GetTotalRevenueAsync(DateTime from, DateTime to);
    Task<int> GetBookingCountAsync(DateTime from, DateTime to);
    Task<IEnumerable<(string WasherId, string WasherName, decimal Rating, int CompletedJobs)>>
        GetLeaderboardAsync(int topN = 10);
}
