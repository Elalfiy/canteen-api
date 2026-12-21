using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Canteen.Models
{
    [Index(nameof(Name), IsUnique = true)]
    public class MenuItems
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(150)]
        public string Name { get; set; } 

        [Range(0.01, double.MaxValue, ErrorMessage = "Price must be greater than 0")]
        public decimal Price { get; set; }

        public bool IsAvailable { get; set; } = true;

        public List<Order>Orders { get; set; }
    }
}
