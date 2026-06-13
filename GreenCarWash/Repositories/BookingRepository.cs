using GreenCarWash.Data;
using GreenCarWash.Models.Entities;
using GreenCarWash.Models.Enums;
using GreenCarWash.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GreenCarWash.Repositories;

public class BookingRepository : BaseRepository<Booking, int>, IBookingRepository
{
    public BookingRepository(AppDbContext context) : base(context) { }

    // Override GetByIdAsync to include related data (navigation properties)
    public override async Task<Booking?> GetByIdAsync(int id)
        => await _context.Bookings
            .Include(b => b.Customer)
            .Include(b => b.Washer)
            .Include(b => b.Car)
            .Include(b => b.ServicePlan)
            .Include(b => b.PromoCode)
            .Include(b => b.BookingAddOns).ThenInclude(ba => ba.AddOn)
            .Include(b => b.Payment)
            .Include(b => b.Order)
            .FirstOrDefaultAsync(b => b.BookingId == id);

    public async Task<IList<Booking>> GetByCustomerIdAsync(string customerId)
    => await _context.Bookings
        .Where(b => b.CustomerId == customerId)
        .OrderByDescending(b => b.CreatedAt)
        .ToListAsync();

    // ── Used by API controllers that need full navigation data ────────
    public async Task<IList<Booking>> GetByCustomerIdWithDetailsAsync(string customerId)
        => await _context.Bookings
            .Include(b => b.ServicePlan)
            .Include(b => b.BookingAddOns).ThenInclude(ba => ba.AddOn)
            .Where(b => b.CustomerId == customerId)
            .OrderByDescending(b => b.CreatedAt)
            .ToListAsync();

    public async Task<IList<Booking>> GetByWasherIdAsync(string washerId)
        => await _context.Bookings
            .Include(b => b.Customer)
            .Include(b => b.ServicePlan)
            .Where(b => b.WasherId == washerId)
            .OrderByDescending(b => b.CreatedAt)
            .ToListAsync();

    // ── Used by tests + simple status queries ─────────────────────────
    public async Task<IList<Booking>> GetByStatusAsync(BookingStatus status)
        => await _context.Bookings
            .Where(b => b.Status == status)
            .OrderBy(b => b.CreatedAt)
            .ToListAsync();

    // ── Used by washer/admin controllers that need customer details ───
    public async Task<IList<Booking>> GetByStatusWithDetailsAsync(BookingStatus status)
        => await _context.Bookings
            .Include(b => b.Customer)
            .Include(b => b.ServicePlan)
            .Where(b => b.Status == status)
            .OrderBy(b => b.CreatedAt)
            .ToListAsync();
}
