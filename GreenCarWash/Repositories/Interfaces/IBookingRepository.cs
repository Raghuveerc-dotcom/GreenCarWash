using GreenCarWash.Models.Entities;
using GreenCarWash.Models.Enums;

namespace GreenCarWash.Repositories.Interfaces;

public interface IBookingRepository
{
    Task<Booking?> GetByIdAsync(int bookingId);
    Task<IList<Booking>> GetByCustomerIdAsync(string customerId);
    Task<IList<Booking>> GetByCustomerIdWithDetailsAsync(string customerId);

    Task<IList<Booking>> GetByWasherIdAsync(string washerId);
    Task<IList<Booking>> GetByStatusAsync(BookingStatus status);
    Task<IList<Booking>> GetByStatusWithDetailsAsync(BookingStatus status);

    Task<IList<Booking>> GetAllAsync();
    Task<Booking> AddAsync(Booking booking);
    Task UpdateAsync(Booking booking);
    Task DeleteAsync(int bookingId);
}
