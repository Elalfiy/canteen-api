using System.ComponentModel.DataAnnotations;

namespace Canteen.Models
{
    public class Wallet
    {

        public int Id { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "Balance cannot be negative")]
        public decimal Balance { get; set; } = 0m;

        public bool IsActive { get; set; } = true;

        public DateTime LastTopUp { get; set; } = DateTime.UtcNow;


        public int CustomerId { get; set; }
        public Customer Customer { get; set; }

    }
}
