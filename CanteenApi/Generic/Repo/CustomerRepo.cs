using Canteen.Generic.IRepo;
using Canteen.Models;
using Canteen.Models.Data;
using Microsoft.EntityFrameworkCore;

namespace Canteen.Generic.Repo
{
    public class CustomerRepo : Repo<Customer>, ICustomer
    {
        public CustomerRepo(ApplicationDbcontext context) : base(context)
        {
        }



        public async Task AddCustomWithWallet(Customer customer, Wallet wallet)
        {
            await Add(customer); 
            await  Savechages(); 

            wallet.CustomerId = customer.Id;

            await _context.Wallets.AddAsync(wallet);
            await _context.SaveChangesAsync();
        }

        public async Task<List<Customer>> GetAllCustomerswithbalance()
        {
            return await _context.Customers
                .Include(x => x.Wallet).ToListAsync();

        }

         public async Task <List<Customer>> GetAllCustomerswithTotalspent()
        {
            return await _context.Customers
                .Include(x=>x.Orders)
                .ToListAsync();
        }

        public async Task<Customer>getbid(int id)
        {
            return await _context.Customers
                .Include(x => x.Orders)
                .FirstOrDefaultAsync(x=>x.Id==id);
        }


     
    }
}
