using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WebApiCrud.Domain.Interface;
using WebApiCrud.Persistence.Interface;

namespace WebApiCrud.Domain.Core
{
    public class EntityDomain<T> : IEntityDomain<T> where T : class
    {
        private readonly IReadRepository<T> _readRepository;
        private readonly IWriteRepository<T> _writeRepository;

        public EntityDomain(IReadRepository<T> readRepository, IWriteRepository<T> writeRepository)
        {
            _readRepository = readRepository;
            _writeRepository = writeRepository;
        }

        public async Task<(IEnumerable<T> Entities, int TotalCount)> GetAllAsync(int page, int pageSize)
        {
            return await _readRepository.GetAllAsync(page, pageSize);
        }

        public async Task<T?> GetByIdAsync(int id)
        {
            return await _readRepository.GetByIdAsync(id);
        }

        public async Task<T> AddAsync(T entity)
        {
            return await _writeRepository.AddAsync(entity);
        }
        public async Task<T> UpdateAsync(T entity)
        {
            return await _writeRepository.UpdateAsync(entity);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var entity = await _readRepository.GetByIdAsync(id);

            if (entity == null)
                return false;

            await _writeRepository.DeleteAsync(id);
            return true;
        }
    }
}
