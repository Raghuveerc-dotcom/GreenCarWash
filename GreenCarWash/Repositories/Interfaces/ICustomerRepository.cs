using GreenCarWash.Models.Entities;

namespace GreenCarWash.Repositories.Interfaces;

public interface ICustomerRepository
{
    Task<ApplicationUser?> GetByIdAsync(string customerId);
    Task<IEnumerable<ApplicationUser>> GetAllActiveAsync();
    Task<ApplicationUser?> GetByEmailAsync(string email);
    Task UpdateAsync(ApplicationUser customer);
    Task ToggleActiveAsync(string customerId);
}
