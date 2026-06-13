using GreenCarWash.Models.Entities;

namespace GreenCarWash.Repositories.Interfaces;

public interface IPaymentRepository
{
    Task<Payment?> GetByIdAsync(int paymentId);
    Task<Payment?> GetByBookingIdAsync(int bookingId);
    Task<Payment> AddAsync(Payment payment);
    Task UpdateAsync(Payment payment);
    Task<IList<Payment>> GetPendingRazorpayPaymentsAsync();
}
