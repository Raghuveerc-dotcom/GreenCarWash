namespace GreenCarWash.Repositories.Interfaces;

public interface IRepository<TEntity, TKey> where TEntity : class
{
    Task<TEntity?> GetByIdAsync(TKey id);
    Task<IList<TEntity>> GetAllAsync();      // IList not IEnumerable
    Task<TEntity> AddAsync(TEntity entity);
    Task UpdateAsync(TEntity entity);        // Task not Task<T>
    Task DeleteAsync(TKey id);
}
