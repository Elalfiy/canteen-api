using Canteen.Generic.IRepo;
using Canteen.Models;
using Canteen.Models.Data;
using Microsoft.EntityFrameworkCore;

namespace Canteen.Generic.Repo
{
    public class MenuRepo : Repo<MenuItems>, IMenu
    {
        public MenuRepo(ApplicationDbcontext context) : base(context)
        {
        }

        public async Task<MenuItems> GetByName(string name)
        {
            return await _context.MenuItems.FirstOrDefaultAsync(x => x.Name == name);
        }

        public async Task<MenuItems> Deletebyid(int id)
        {
            return await _context.MenuItems.Include(x=>x.Orders).FirstOrDefaultAsync(x => x.Id == id);


        }
    }
}
