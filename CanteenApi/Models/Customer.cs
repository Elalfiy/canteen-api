using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Canteen.Models
{
    [Index(nameof(Email),IsUnique=true)]
    public class Customer
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string FullName { get; set; }

        
        [MaxLength(50)]
        public string Role { get; set; }

        
        public int? Class { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; } 

        [Phone]
        public string Phone { get; set; }


        public Wallet Wallet { get; set; }

        public List<Order> Orders { get; set; } = new List<Order>();
    }
}
