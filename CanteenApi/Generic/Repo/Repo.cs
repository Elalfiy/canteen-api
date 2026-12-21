using Canteen.Generic.IRepo;
using Canteen.Models.Data;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace Canteen.Generic.Repo
{
    public class Repo<T> : IRepo<T> where T : class
    {

        protected readonly ApplicationDbcontext _context;
        private readonly DbSet<T> _dbSet;

        public Repo(ApplicationDbcontext context)
        {
            _context= context;
            _dbSet= context.Set<T>();
        }

        public async Task Add(T Entity)
        {
           await _dbSet.AddAsync(Entity);
        }

        public void Delete(T Entity)
        {
          _dbSet.Remove(Entity);
        }

        public Task<IEnumerable<T>> GetAllAsync()
        {
            throw new NotImplementedException();
        }

        public async Task<T> GetByIdAsync(int id)
        {
               return await _dbSet.FindAsync(id);
        }
         
        public async Task Savechages()
        {
            await _context.SaveChangesAsync();
        }

        public void  Update(T Entity)
        {
             _dbSet.Update(Entity);
        }
    }
}
