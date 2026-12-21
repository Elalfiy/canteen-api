using Canteen.Dtos.order;
using System.ComponentModel.DataAnnotations;

namespace Canteen.Models
{
    public class Order
    {
        public int Id { get; set; }

        [Required]
        public DateTime OrderDate { get; set; } = DateTime.UtcNow; // auto-generated

        [MaxLength(30)]
        public string Status { get; set; } = "Pending"; // مثال: Pending, Completed, Cancelled

        [Range(0, double.MaxValue)]
        public decimal TotalAmount { get; set; } // يحسب في الريبو/الخدمة عند الإنشاء



        public List<MenuItems> MenuItems { get; set; }


        public int CustomerId { get; set; }

        public Customer Customer { get; set; }

    
    }
}
