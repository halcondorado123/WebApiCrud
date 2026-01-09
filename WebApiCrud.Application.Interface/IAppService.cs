using System.Threading.Tasks;
using WebApiCrud.Domain.Entities.Pagination;

namespace WebApiCrud.Application.Interface
{
    public interface IAppService<TCreateDto, TUpdateDto, TViewModel>
         where TCreateDto : class
         where TUpdateDto : class
         where TViewModel : class
    {
        Task<PagedResult<TViewModel>> GetAllAsync(int page, int pageSize);
        Task<TViewModel> GetByIdAsync(int id);

        Task<TViewModel> CreateAsync(TCreateDto dto);
        Task<TViewModel> UpdateAsync(int id, TUpdateDto dto);
        Task DeleteAsync(int id);
    }
}
