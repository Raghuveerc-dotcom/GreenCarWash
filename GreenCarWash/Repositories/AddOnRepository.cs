using GreenCarWash.Data;
using GreenCarWash.Models.Entities;
using GreenCarWash.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GreenCarWash.Repositories;

public class AddOnRepository : BaseRepository<AddOn, int>, IAddOnRepository
{
    private new readonly AppDbContext _context;

    public AddOnRepository(AppDbContext context) : base(context)
    {
        _context = context;
    }

    public async Task<IEnumerable<AddOn>> GetByIdsAsync(IEnumerable<int> ids)
    {
        return await _context.AddOns
            .Where(a => ids.Contains(a.AddOnId) && a.IsActive)
            .ToListAsync();
    }

    public async Task<IEnumerable<AddOn>> GetActiveAsync()
    {
        return await _context.AddOns
            .Where(a => a.IsActive)
            .OrderBy(a => a.Price)
            .ToListAsync();
    }
}
