using GreenCarWash.Models.Entities;

namespace GreenCarWash.Repositories.Interfaces;

public interface IAddOnRepository : IRepository<AddOn, int>
{
    Task<IEnumerable<AddOn>> GetByIdsAsync(IEnumerable<int> ids);
    Task<IEnumerable<AddOn>> GetActiveAsync();
}
