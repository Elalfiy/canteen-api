using System.ComponentModel.DataAnnotations;

namespace Canteen.Dtos.order
{
    public class ReadorderDto
    {

        public int Id { get; set; }

        [Required]
        public DateTime OrderDate { get; set; } = DateTime.UtcNow; // auto-generated

        [MaxLength(30)]
        public string Status { get; set; } = "Pending"; // مثال: Pending, Completed, Cancelled

        [Range(0, double.MaxValue)]
        public decimal TotalAmount { get; set; } // يحسب في الريبو/الخدمة عند الإنشاء



       public walletReadDto walletReadDto { get; set; }
    }
}
