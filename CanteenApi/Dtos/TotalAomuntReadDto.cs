using System.ComponentModel.DataAnnotations;

namespace Canteen.Dtos
{
    public class TotalAomuntReadDto
    {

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

        public decimal totalspent { get; set; }
        public int numoforders { get; set; }

    }


}
