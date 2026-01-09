namespace WebApiCrud.Domain.Interface
{
    public interface IEntityDomain<T> where T : class
    {
        Task<(IEnumerable<T> Entities, int TotalCount)> GetAllAsync(int page, int pageSize);
        Task<T?> GetByIdAsync(int id);
        Task<T> AddAsync(T entity);
        Task<T> UpdateAsync(T entity);
        Task<bool> DeleteAsync(int id);
    }
}
