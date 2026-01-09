using Dapper;
using System.Data;
using WebApiCrud.Persistence.Data;
using WebApiCrud.Persistence.Interface;

namespace WebApiCrud.Persistence.Repository
{
    public class ReadRepository<T> : IReadRepository<T> where T : class
    {
        private readonly AppDbContext _context;

        public ReadRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<T?> GetByIdAsync(int id)
        {
            using var conn = _context.CreateConnection();

            return await conn.QueryFirstOrDefaultAsync<T>(
                "[CRU].[sp_Product_GetById]",
                new { Id = id },
                commandType: CommandType.StoredProcedure
            );
        }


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
