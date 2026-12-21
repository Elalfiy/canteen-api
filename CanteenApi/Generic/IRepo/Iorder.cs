using Canteen.Models;

namespace Canteen.Generic.IRepo
{
    public interface Iorder : IRepo<Order>
    {

        public Task<List<Order>> Getorderwithcus();
        public Task<List<Order>> orderwihitems(int id);

        public Task<Order> putorderstuts(int id);
        public Task<Order> deleteor(int id);


        public Task<List<Order>>  summary();


    }
}
