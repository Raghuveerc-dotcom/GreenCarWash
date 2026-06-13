using GreenCarWash.Data;
using GreenCarWash.Models.Entities;
using GreenCarWash.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GreenCarWash.Repositories;

public class CarRepository : BaseRepository<Car, int>, ICarRepository
{
    private new readonly AppDbContext _context;

    public CarRepository(AppDbContext context) : base(context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Car>> GetByCustomerIdAsync(string customerId)
    {
        return await _context.Cars
            .Where(c => c.CustomerId == customerId && c.IsActive)
            .OrderByDescending(c => c.CreatedAt)
            .ToListAsync();
    }

    public async Task<Car?> GetByLicensePlateAsync(string licensePlate)
    {
        return await _context.Cars
            .FirstOrDefaultAsync(c => c.LicensePlate == licensePlate && c.IsActive);
    }

    public async Task<bool> ExistsAsync(int carId, string customerId)
    {
        return await _context.Cars
            .AnyAsync(c => c.CarId == carId && c.CustomerId == customerId && c.IsActive);
    }
}
