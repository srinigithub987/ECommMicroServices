using System.Linq.Expressions;

namespace eComm.OrderPay.Api.Domain.Interfaces
{
    public interface IGenericRepository<T> where T : class
    {
        T GetSingleByCondition(Expression<Func<T, bool>> predicate);
        Task<T> GetSingleByConditionAsync(Expression<Func<T, bool>> predicate);
        IEnumerable<T> GetAll();
        Task<IEnumerable<T>> GetAllAsync();
        T GetById(object id);
    }
}
