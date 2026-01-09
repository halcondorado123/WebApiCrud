using Dapper;
using System.Data;
using WebApiCrud.Domain.Entities.Models;
using WebApiCrud.Persistence.Data;
using WebApiCrud.Persistence.Interface;

namespace WebApiCrud.Persistence.Repository
{
    public class WriteRepository<T> : IWriteRepository<T> where T : class
    {
        private readonly AppDbContext _context;

        public WriteRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<T> AddAsync(T entity)
        {
            using var conn = _context.CreateConnection();

            if (entity is ProductDetailME p)
            {
                var parameters = new
                {
                    p.ProductCode,
                    p.ProductName,
                    p.Quantity,
                    p.Price,
                    Discount = p.Discount ?? 0m
                };

                var created = await conn.QuerySingleAsync<ProductDetailME>(
                    "[CRU].[sp_Product_Create]",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );

                return (T)(object)created;
            }

            throw new NotImplementedException($"AddAsync no implementado para {typeof(T).Name}");
        }

        public async Task<T> UpdateAsync(T entity)
        {
            using var conn = _context.CreateConnection();

            if (entity is ProductDetailME p)
            {
                var parameters = new
                {
                    p.Id,
                    p.ProductCode,
                    p.ProductName,
                    p.Quantity,
                    p.Price,
                    Discount = p.Discount ?? 0m
                };

                var updated = await conn.QuerySingleOrDefaultAsync<ProductDetailME>(
                    "[CRU].[sp_Product_Update]",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );

                if (updated == null)
                    throw new KeyNotFoundException($"Product with Id {p.Id} not found.");

                return (T)(object)updated;
            }

            throw new NotImplementedException($"UpdateAsync no implementado para {typeof(T).Name}");
        }

        public async Task<bool> DeleteAsync(int id)
        {
            using var conn = _context.CreateConnection();

            var affected = await conn.ExecuteAsync(
                "[CRU].[sp_Product_Delete]",
                new { Id = id },
                commandType: CommandType.StoredProcedure
            );

            return affected > 0; 
        }
    }
}
