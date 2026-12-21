using Canteen.Models;

namespace Canteen.Generic.IRepo
{
    public interface IRepo<T>where T : class

    {

        Task<IEnumerable<T>> GetAllAsync();
        Task<T> GetByIdAsync(int id);
        Task Add(T Entity);

        void Delete(T Entity);
        void Update(T Entity);

        Task Savechages();
       
    }
}
