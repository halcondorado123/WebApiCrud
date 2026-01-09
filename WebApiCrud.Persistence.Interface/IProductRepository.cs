using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WebApiCrud.Domain.Entities.Pagination;

namespace WebApiCrud.Persistence.Interface
{
    internal interface IProductRepository
    {
        Task<PagedResult<ProductoViewModel>> GetAllAsync(int page, int pageSize);
        Task<ProductoViewModel?> GetByIdAsync(int id);
        Task<ProductoViewModel> CreateAsync(CrearProductoDto dto);
        Task<ProductoViewModel> UpdateAsync(int id, CrearProductoDto dto);
        Task<bool> DeleteAsync(int id);
    }
}
