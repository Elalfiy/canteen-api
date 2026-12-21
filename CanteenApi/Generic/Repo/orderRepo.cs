using Canteen.Generic.IRepo;
using Canteen.Models;
using Canteen.Models.Data;
using Microsoft.EntityFrameworkCore;

namespace Canteen.Generic.Repo
{
    public class orderRepo : Repo<Order>, Iorder
    {
        public orderRepo(ApplicationDbcontext context) : base(context)
        {
        }

        public async Task<Order> deleteor(int id)
        {
            return await _context.OrderItems.FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<List<Order> >Getorderwithcus()
        {
           return await _context.OrderItems.Include(x=>x.Customer).ToListAsync();
        }

   

        public async Task<List<Order>> orderwihitems(int id)
        {
                   return  await _context.OrderItems
                .Include(o => o.MenuItems)
                .Where(o => o.CustomerId == id)
                .ToListAsync();

        }

        public async Task<Order> putorderstuts(int id )
        {

            return await _context.OrderItems.FirstOrDefaultAsync(x=>x.Id==id);
            
        }

        public async Task<List<Order>> summary()
        {
            return await _context.OrderItems.Include(x=>x.MenuItems).ToListAsync();
        }

    }
}
