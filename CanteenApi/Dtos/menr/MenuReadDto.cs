using Canteen.Models;
using System.ComponentModel.DataAnnotations;

namespace Canteen.Dtos.menr
{
    public class MenuReadDto
    {


        [Required]
        [MaxLength(150)]
        public string Name { get; set; }

        [Range(0.01, double.MaxValue, ErrorMessage = "Price must be greater than 0")]
        public decimal Price { get; set; }

        public bool IsAvailable { get; set; } = true;




    }
}
