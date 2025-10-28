using eComm.Catalog.API.Domain.Interfaces;
using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;

namespace eComm.Catalog.API.Infrastructure.Repositories
{
    public class GenericRepository<T> : IGenericRepository<T> where T : class
    {
        private readonly CatalogDBContext _context;
        private readonly DbSet<T> _dbSet;

        public GenericRepository(CatalogDBContext catalogDBContext)
        {
            _context = catalogDBContext;
            _dbSet = _context.Set<T>();
        }

        public IEnumerable<T> GetAll()
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<T>> GetAllAsync()
        {
            throw new NotImplementedException();
        }

        public T GetById(object id)
        {
            throw new NotImplementedException();
        }

        public T GetSingleByCondition(Expression<Func<T, bool>> predicate)
        {
            // Use Where and FirstOrDefault on the DbSet
            return _dbSet.FirstOrDefault(predicate)!;
        }

        public async Task<T> GetSingleByConditionAsync(Expression<Func<T, bool>> predicate)
        {
            // Use Where and FirstOrDefaultAsync on the DbSet
            return await _dbSet.FirstOrDefaultAsync(predicate)!;
        }

        public T Post(T entity)
        {
            throw new NotImplementedException();
        }
    }
}
