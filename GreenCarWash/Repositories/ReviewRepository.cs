using GreenCarWash.Data;
using GreenCarWash.Models.Entities;
using GreenCarWash.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GreenCarWash.Repositories;

public class ReviewRepository : BaseRepository<Review, int>, IReviewRepository
{
    private new readonly AppDbContext _context;

    public ReviewRepository(AppDbContext context) : base(context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Review>> GetByRevieweeIdAsync(string revieweeId)
    {
        return await _context.Reviews
            .Where(r => r.RevieweeId == revieweeId)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();
    }

    public async Task<IEnumerable<Review>> GetByBookingIdAsync(int bookingId)
    {
        return await _context.Reviews
            .Where(r => r.BookingId == bookingId)
            .ToListAsync();
    }
}
