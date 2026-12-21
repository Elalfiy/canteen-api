using Canteen.Models;

namespace Canteen.Generic.IRepo
{
    public interface IMenu:IRepo<MenuItems>
    {


        Task<MenuItems> Deletebyid(int id);

        Task<MenuItems> GetByName(string name);
    
    }
}
