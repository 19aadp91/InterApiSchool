using Infrastructure.Utils.Repository;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Utils.UnitOfWork
{
    public interface IUnitOfWork<T> where T : DbContext
    {
        void Dispose();

        IRepository<TItem> Repository<TItem>() where TItem : class;

        void Save();

        Task SaveAsync();
    }
}
