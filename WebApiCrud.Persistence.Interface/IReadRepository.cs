using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WebApiCrud.Persistence.Interface
{
    public interface IReadRepository<T> where T : class
    {
        Task<(IEnumerable<T> Entities, int TotalCount)> GetAllAsync(int page, int pageSize);
        Task<T?> GetByIdAsync(int id);
    }
}