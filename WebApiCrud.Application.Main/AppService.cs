using AutoMapper;
using WebApiCrud.Application.Interface;
using WebApiCrud.Domain.Entities.Pagination;
using WebApiCrud.Domain.Interface;
using System.Collections.Generic;
using System.Threading.Tasks;

public class AppService<TEntity, TCreateDto, TUpdateDto, TViewModel>
    : IAppService<TCreateDto, TUpdateDto, TViewModel>
    where TEntity : class
    where TCreateDto : class
    where TUpdateDto : class
    where TViewModel : class
{
    protected readonly IEntityDomain<TEntity> _domain;
    protected readonly IMapper _mapper;

    public AppService(IEntityDomain<TEntity> domain, IMapper mapper)
    {
        _domain = domain;
        _mapper = mapper;
    }

    // GET all with pagination
    public async Task<PagedResult<TViewModel>> GetAllAsync(int page, int pageSize)
    {
        var (entities, total) = await _domain.GetAllAsync(page, pageSize);

        return new PagedResult<TViewModel>
        {
            Items = _mapper.Map<IEnumerable<TViewModel>>(entities),
            TotalCount = total,
            Page = page,
            PageSize = pageSize
        };
    }

    // GET by Id
    public async Task<TViewModel> GetByIdAsync(int id)
    {
        var entity = await _domain.GetByIdAsync(id)
            ?? throw new KeyNotFoundException($"Entity of type {typeof(TEntity).Name} with id {id} not found.");

        return _mapper.Map<TViewModel>(entity);
    }

    // CREATE
    public async Task<TViewModel> CreateAsync(TCreateDto dto)
    {
        var entity = _mapper.Map<TEntity>(dto);

        entity = await _domain.AddAsync(entity);

        return _mapper.Map<TViewModel>(entity);
    }

    // UPDATE
    public async Task<TViewModel> UpdateAsync(int id, TUpdateDto dto)
    {
        var entity = await _domain.GetByIdAsync(id)
            ?? throw new KeyNotFoundException($"Entity of type {typeof(TEntity).Name} with id {id} not found.");

        _mapper.Map(dto, entity);

        entity = await _domain.UpdateAsync(entity);

        return _mapper.Map<TViewModel>(entity);
    }

    // DELETE
    public async Task DeleteAsync(int id)
    {
        var success = await _domain.DeleteAsync(id);
        if (!success)
            throw new KeyNotFoundException($"Entity of type {typeof(TEntity).Name} with id {id} not found.");
    }
}
