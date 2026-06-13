using GreenCarWash.Data;
using GreenCarWash.Models.Entities;
using GreenCarWash.Models.Enums;
using GreenCarWash.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GreenCarWash.Repositories;

public class PaymentRepository : BaseRepository<Payment, int>, IPaymentRepository
{
    public PaymentRepository(AppDbContext context) : base(context) { }

    public async Task<Payment?> GetByBookingIdAsync(int bookingId)
        => await _context.Payments
            .Include(p => p.Booking)
            .FirstOrDefaultAsync(p => p.BookingId == bookingId);

    public new async Task<Payment?> GetByIdAsync(int id)
    {
        return await _context.Payments
            .Include(p => p.Booking)
                .ThenInclude(b => b.Customer)
            .Include(p => p.Booking)
                .ThenInclude(b => b.ServicePlan)
            .Include(p => p.Booking)
                .ThenInclude(b => b.AddOns)
            .Include(p => p.Booking)
                .ThenInclude(b => b.Washer)
            .FirstOrDefaultAsync(p => p.PaymentId == id);
    }

    public async Task<IList<Payment>> GetPendingRazorpayPaymentsAsync()
    {
        return await _context.Payments
            .Include(p => p.Booking)
                .ThenInclude(b => b.Customer)
            .Where(p => p.Status == PaymentStatus.Pending
                     && p.RazorpayOrderId != null
                     && p.PaymentLinkUrl != null)
            .ToListAsync();
    }
}
