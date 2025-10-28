using System.Linq.Expressions;

namespace eComm.Catalog.API.Domain.Interfaces
{
    public interface IGenericRepository<T> where T : class
    {
        T GetSingleByCondition(Expression<Func<T, bool>> predicate);
        Task<T> GetSingleByConditionAsync(Expression<Func<T, bool>> predicate);
        IEnumerable<T> GetAll();
        Task<IEnumerable<T>> GetAllAsync();
        T GetById(object id);
        T Post(T entity);
    }
}
