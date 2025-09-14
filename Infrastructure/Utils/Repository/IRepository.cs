using System.Linq.Expressions;

namespace Infrastructure.Utils.Repository
{
    public interface IRepository<T> where T : class
    {
        Task<IEnumerable<T>> GetAsync(Expression<Func<T, bool>>? filter = null, Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = null, string includeProperties = "");
        Task InsertAsync(T entity);
        Task AddRangeAsync(IEnumerable<T> entities);
        void Delete(T entityToDelete);
        void DeleteRange(IEnumerable<T> entityToDelete);
        void Update(T entityToUpdate);
    }
}
