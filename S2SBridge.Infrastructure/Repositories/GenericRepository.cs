using S2SBridge.Application.Interfaces;
using S2SBridge.Domain.Common;
using S2SBridge.Infrastructure.Persistence;

namespace S2SBridge.Infrastructure.Repositories
{
    public class GenericRepository<T> : IGenericRepository<T> where T : BaseEntity
    {
        private readonly ApplicationDbContext context;

        public GenericRepository(ApplicationDbContext context)
        {
            this.context = context;
        }
        public void Add(T entity)
        {
            context.Set<T>().Add(entity);
        }

        public void Delete(T entity)
        {
            context.Set<T>().Remove(entity);
        }

        public IQueryable<T> GetAll()
        {
           return context.Set<T>();
        }

        public async Task<T?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return await context.Set<T>().FindAsync(id, cancellationToken);
        }

        public void Update(T entity)
        {
            context.Set<T>().Update(entity);
        }
    }
}
