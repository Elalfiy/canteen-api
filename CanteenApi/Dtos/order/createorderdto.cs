using System.ComponentModel.DataAnnotations;

namespace Canteen.Dtos.order
{
    public class createorderdto
    {

    

        [Required]
        public DateTime OrderDate { get; set; } = DateTime.UtcNow; 

        [MaxLength(30)]
        public string Status { get; set; } = "Pending";

        [Range(0, double.MaxValue)]
        public decimal TotalAmount { get; set; } 


        public int CustomerId { get; set; }

        public List<int> MenuItemIds { get; set; }
    }
}
