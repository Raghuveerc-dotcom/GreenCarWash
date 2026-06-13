using GreenCarWash.Data;
using GreenCarWash.Models.Entities;
using GreenCarWash.Models.Enums;
using GreenCarWash.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GreenCarWash.Repositories;

public class ReportRepository : IReportRepository
{
    private readonly AppDbContext _context;

    public ReportRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Booking>> GetBookingsInRangeAsync(DateTime from, DateTime to)
    {
        return await _context.Bookings
            .Include(b => b.ServicePlan)
            .Include(b => b.Customer)
            .Where(b => b.CreatedAt >= from && b.CreatedAt <= to)
            .OrderByDescending(b => b.CreatedAt)
            .ToListAsync();
    }

    public async Task<decimal> GetTotalRevenueAsync(DateTime from, DateTime to)
    {
        return await _context.Payments
            .Where(p => p.Status == PaymentStatus.Success
                     && p.CreatedAt >= from && p.CreatedAt <= to)
            .SumAsync(p => p.Amount);
    }

    public async Task<int> GetBookingCountAsync(DateTime from, DateTime to)
    {
        return await _context.Bookings
            .CountAsync(b => b.CreatedAt >= from && b.CreatedAt <= to);
    }

    public async Task<IEnumerable<(string WasherId, string WasherName, decimal Rating, int CompletedJobs)>>
        GetLeaderboardAsync(int topN = 10)
    {
        var data = await _context.Bookings
            .Where(b => b.Status == BookingStatus.Completed && b.WasherId != null)
            .GroupBy(b => new { b.WasherId, b.Washer!.FirstName, b.Washer.LastName, b.Washer.AverageRating })
            .Select(g => new
            {
                g.Key.WasherId,
                WasherName = g.Key.FirstName + " " + g.Key.LastName,
                g.Key.AverageRating,
                CompletedJobs = g.Count()
            })
            .OrderByDescending(x => x.AverageRating)
            .Take(topN)
            .ToListAsync();

        return data.Select(d => (d.WasherId!, d.WasherName, d.AverageRating ?? 0m, d.CompletedJobs));
    }
}
