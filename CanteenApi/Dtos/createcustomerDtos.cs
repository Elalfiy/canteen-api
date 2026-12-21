using System.ComponentModel.DataAnnotations;

namespace Canteen.Dtos
{
    public class createcustomerDtos
    {

        public string FullName { get; set; }
        public string Role { get; set; }
        public int? Class { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }

        // Wallet info
        public decimal WalletBalance { get; set; }


    


    }
}
