using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Infrastructure.Utils.Repository
{
    public class Repository<T>(DbContext context) : IRepository<T> where T : class
    {
        private readonly DbContext _context = context;
        private readonly DbSet<T> _entities = context.Set<T>();

        public virtual async Task<IEnumerable<T>> GetAsync(Expression<Func<T, bool>>? filter = null, Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = null, string includeProperties = "")
        {
            return await BuildQuery(filter, orderBy, includeProperties).AsNoTracking().ToListAsync();
        }

        public virtual async Task InsertAsync(T entity) => await _entities.AddAsync(entity);

        public virtual async Task AddRangeAsync(IEnumerable<T> entities) => await _entities.AddRangeAsync(entities);

        public virtual void Delete(T entityToDelete)
        {
            if (entityToDelete != null)
            {
                if (_context.Entry(entityToDelete).State == EntityState.Detached)
                {
                    _entities.Attach(entityToDelete);
                }
                _entities.Remove(entityToDelete);
            }
        }

        public virtual void DeleteRange(IEnumerable<T> entityToDelete)
        {
            if (entityToDelete != null && entityToDelete.Any())
            {
                if (_context.Entry(entityToDelete.First()).State == EntityState.Detached)
                {
                    _entities.AttachRange(entityToDelete);
                }
                _entities.RemoveRange(entityToDelete);
            }
        }

        public virtual void Update(T entityToUpdate)
        {
            _entities.Attach(entityToUpdate);
            _context.Entry(entityToUpdate).State = EntityState.Modified;
        }

        private IQueryable<T> BuildQuery(Expression<Func<T, bool>>? filter = null, Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = null, string includeProperties = "")
        {
            IQueryable<T> query = _entities;

            if (filter != null)
            {
                query = query.Where(filter);
            }
            foreach (var includeProperty in includeProperties.Split
                (new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
            {
                query = query.Include(includeProperty);
            }
            if (orderBy != null)
            {
                query = orderBy(query);
            }

            return query;
        }
    }
}
