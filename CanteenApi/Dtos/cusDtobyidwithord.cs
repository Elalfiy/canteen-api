using Canteen.Models;

namespace Canteen.Dtos
{
    public class cusDtobyidwithord
    {

        public string FullName { get; set; }
        public string Role { get; set; }
        public string Phone { get; set; }


        public List<orderReadDto>? Readorders { get; set; }



    }
}
