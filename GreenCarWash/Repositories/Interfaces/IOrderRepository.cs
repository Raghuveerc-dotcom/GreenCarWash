using GreenCarWash.Models.Entities;
using GreenCarWash.Models.Enums;

namespace GreenCarWash.Repositories.Interfaces;

public interface IOrderRepository : IRepository<Order, int>
{
    Task<IEnumerable<Order>> GetAllAsync();
    Task<Order?> GetByIdAsync(int id);
    Task<Order?> GetByBookingIdAsync(int bookingId);
    Task<IEnumerable<Order>> GetByStatusAsync(BookingStatus status);
    Task<IEnumerable<Order>> GetByWasherIdAsync(string washerId);
}
