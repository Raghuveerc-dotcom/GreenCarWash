using GreenCarWash.Data;
using GreenCarWash.Models.Entities;
using GreenCarWash.Models.Enums;
using GreenCarWash.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GreenCarWash.Repositories;

public class OrderRepository : BaseRepository<Order, int>, IOrderRepository
{
    private new readonly AppDbContext _context;

    public OrderRepository(AppDbContext context) : base(context)
    {
        _context = context;
    }

    // ── Override GetByIdAsync — base version has no Include ──────────
    public override async Task<Order?> GetByIdAsync(int id)
        => await _context.Orders
            .Include(o => o.Booking)
                .ThenInclude(b => b.Customer)
            .Include(o => o.Booking)
                .ThenInclude(b => b.ServicePlan)
            .FirstOrDefaultAsync(o => o.OrderId == id);

    // ── GetAllAsync with full navigation data ────────────────────────
    public async Task<IEnumerable<Order>> GetAllAsync()
        => await _context.Orders
            .Include(o => o.Booking)
                .ThenInclude(b => b.Customer)
            .Include(o => o.Booking)
                .ThenInclude(b => b.ServicePlan)
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync();

    // ── GetByBookingIdAsync ──────────────────────────────────────────
    public async Task<Order?> GetByBookingIdAsync(int bookingId)
        => await _context.Orders
            .Include(o => o.Booking)
                .ThenInclude(b => b.Customer)
            .Include(o => o.Booking)
                .ThenInclude(b => b.ServicePlan)
            .FirstOrDefaultAsync(o => o.BookingId == bookingId);

    // ── GetByStatusAsync ─────────────────────────────────────────────
    public async Task<IEnumerable<Order>> GetByStatusAsync(BookingStatus status)
        => await _context.Orders
            .Include(o => o.Booking)
                .ThenInclude(b => b.Customer)
            .Include(o => o.Booking)
                .ThenInclude(b => b.ServicePlan)
            .Where(o => o.Status == status)
            .OrderByDescending(o => o.Booking.CreatedAt)
            .ToListAsync();

    // ── GetByWasherIdAsync ───────────────────────────────────────────
    public async Task<IEnumerable<Order>> GetByWasherIdAsync(string washerId)
        => await _context.Orders
            .Include(o => o.Booking)
                .ThenInclude(b => b.Customer)
            .Include(o => o.Booking)
                .ThenInclude(b => b.ServicePlan)
            .Where(o => o.AssignedById == washerId
                     || o.Booking.WasherId == washerId)
            .OrderByDescending(o => o.Booking.CreatedAt)
            .ToListAsync();
}
