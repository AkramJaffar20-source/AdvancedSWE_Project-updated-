using System.Linq.Expressions;

namespace AdvSWEProject.Repos.GenericRepos
{
    public interface IGenericRepo<T> where T: class
    {
        Task<IEnumerable<T>> GetAllAsync(params Expression<Func<T, object>>[]includes);
        Task<T?> GetByIdAsync(Guid id,params Expression<Func<T, object>>[]includes);
        Task<T> AddAsync(T entity);
        void Update(T entity);
        void Delete(Guid id);
        Task SaveChangesAsync();
    }
}
