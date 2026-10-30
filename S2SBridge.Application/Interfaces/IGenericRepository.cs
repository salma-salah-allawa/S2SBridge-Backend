using S2SBridge.Domain.Common;


namespace S2SBridge.Application.Interfaces
{
    public interface IGenericRepository<T> where T:BaseEntity
    {
         Task<T?> GetByIdAsync(Guid id,CancellationToken cancellationToken=default);
         IQueryable<T> GetAll();
         void Add(T entity);
         void Update(T entity);
         void Delete(T entity);
    }
}
