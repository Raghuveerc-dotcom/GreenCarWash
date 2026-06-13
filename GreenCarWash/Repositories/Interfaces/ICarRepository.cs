using GreenCarWash.Models.Entities;

namespace GreenCarWash.Repositories.Interfaces;

public interface ICarRepository : IRepository<Car, int>
{
    Task<IEnumerable<Car>> GetByCustomerIdAsync(string customerId);
    Task<Car?> GetByLicensePlateAsync(string licensePlate);
    Task<bool> ExistsAsync(int carId, string customerId);
}
