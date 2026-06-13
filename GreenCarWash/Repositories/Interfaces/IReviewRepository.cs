using GreenCarWash.Models.Entities;

namespace GreenCarWash.Repositories.Interfaces;

public interface IReviewRepository : IRepository<Review, int>
{
    Task<IEnumerable<Review>> GetByRevieweeIdAsync(string revieweeId);
    Task<IEnumerable<Review>> GetByBookingIdAsync(int bookingId);
}
