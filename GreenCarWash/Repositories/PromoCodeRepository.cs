using GreenCarWash.Data;
using GreenCarWash.Models.Entities;
using GreenCarWash.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GreenCarWash.Repositories;

public class PromoCodeRepository : BaseRepository<PromoCode, int>, IPromoCodeRepository
{
    public PromoCodeRepository(AppDbContext context) : base(context) { }

    public async Task<PromoCode?> GetByCodeAsync(string code)
        => await _context.PromoCodes
            .FirstOrDefaultAsync(p => p.Code == code && p.IsActive);

    public override async Task<PromoCode?> GetByIdAsync(int id) => await base.GetByIdAsync(id);

    public override async Task<IList<PromoCode>> GetAllAsync() => await base.GetAllAsync();
}
