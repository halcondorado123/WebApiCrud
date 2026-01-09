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

        // ADD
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

        // UPDATE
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

        // DELETE
        public async Task<bool> DeleteAsync(int id)
        {
            using var conn = _context.CreateConnection();

            var affected = await conn.ExecuteAsync(
                "[CRU].[sp_Product_Delete]",
                new { Id = id },
                commandType: CommandType.StoredProcedure
            );

            return affected > 0; // si no eliminó nada, AppService lanzará KeyNotFoundException
        }

        // GET by Id
        public async Task<T?> GetByIdAsync(int id)
        {
            using var conn = _context.CreateConnection();

            return await conn.QueryFirstOrDefaultAsync<T>(
                "[CRU].[sp_Product_GetById]",
                new { Id = id },
                commandType: CommandType.StoredProcedure
            );
        }

        // GET all
        public async Task<(IEnumerable<T>, int)> GetAllAsync(int page, int pageSize)
        {
            using var conn = _context.CreateConnection();

            using var multi = await conn.QueryMultipleAsync(
                "[CRU].[sp_Product_GetAll]",
                new { Page = page, PageSize = pageSize },
                commandType: CommandType.StoredProcedure
            );

            var data = await multi.ReadAsync<T>();
            var total = await multi.ReadFirstAsync<int>();

            return (data, total);
        }
}
}
