using System.ComponentModel.DataAnnotations;

namespace Canteen.Dtos
{
    public class orderReadDto
    {
        public int Id { get; set; }

        [Required]
        public DateTime OrderDate { get; set; } = DateTime.UtcNow;

        [MaxLength(30)]
        public string Status { get; set; } = "Pending"; // مثال: Pending, Completed, Cancelled

        [Range(0, double.MaxValue)]
        public decimal TotalAmount { get; set; }

    }
}
