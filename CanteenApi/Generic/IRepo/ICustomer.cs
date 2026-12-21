using Canteen.Models;

namespace Canteen.Generic.IRepo
{
    public interface ICustomer:IRepo<Customer>
    {


        Task AddCustomWithWallet(Customer customer, Wallet wallet);

        Task<List<Customer>> GetAllCustomerswithbalance();
        Task<List<Customer>> GetAllCustomerswithTotalspent();


        Task<Customer>getbid(int id);



    }
}
