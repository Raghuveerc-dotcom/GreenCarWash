using GreenCarWash.Models.Entities;

namespace GreenCarWash.Repositories.Interfaces;

public interface IPromoCodeRepository
{
    Task<PromoCode?> GetByCodeAsync(string code);
    Task<PromoCode?> GetByIdAsync(int id);
    Task<IList<PromoCode>> GetAllAsync();
    Task<PromoCode> AddAsync(PromoCode promoCode);
    Task UpdateAsync(PromoCode promoCode);
}
