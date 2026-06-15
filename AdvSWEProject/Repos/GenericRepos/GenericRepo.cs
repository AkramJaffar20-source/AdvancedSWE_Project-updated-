using AdvSWEProject.Data;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace AdvSWEProject.Repos.GenericRepos
{
    public class GenericRepo<T> : IGenericRepo<T> where T : class
    {
        protected readonly AppDbContext _context;
        public GenericRepo(AppDbContext context)
        {
            _context = context;   
        }
        public async Task<T> AddAsync(T entity)
        {
            await _context.Set<T>().AddAsync(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public void Delete(Guid id)
        {
            var entitiy = _context.Set<T>().Find(id);
            if(entitiy!=null)
            {
              _context.Set<T>().Remove(entitiy);
              _context.SaveChanges();
            }
        }

        public async Task<IEnumerable<T>> GetAllAsync(params Expression<Func<T, object>>[] includes)
        {
            IQueryable<T> Query = _context.Set<T>();
            foreach(var include in includes)
            {
                Query = Query.Include(include);
            }
            return await Query.ToListAsync();
        }

        public async Task<T?> GetByIdAsync(Guid id, params Expression<Func<T, object>>[]includes)
        {
            IQueryable<T> Query = _context.Set<T>();
            foreach(var include in includes)
            {
                Query = Query.Include(include);
            }
            return await Query.FirstOrDefaultAsync(e => EF.Property<Guid>(e, "Id") == id);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }

        public void Update(T entity)
        {
             _context.Set<T>().Update(entity);
            _context.SaveChanges();
        }
    }
}
