using GreenCarWash.Models.Entities;

namespace GreenCarWash.Repositories.Interfaces;

public interface IWasherRepository
{
    Task<ApplicationUser?> GetByIdAsync(string washerId);
    Task<IEnumerable<ApplicationUser>> GetAllActiveAsync();
    Task<ApplicationUser?> GetByEmailAsync(string email);
    Task UpdateAsync(ApplicationUser washer);
    Task ToggleActiveAsync(string washerId);
}
