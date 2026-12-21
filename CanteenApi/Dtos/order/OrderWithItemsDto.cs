namespace Canteen.Dtos.order
{
    public class OrderWithItemsDto
    {

        public int Id { get; set; }
        public DateTime OrderDate { get; set; }
        public string Status { get; set; }
        public decimal TotalAmount { get; set; }
        public List<MenuItemReadDto> Items { get; set; }
    }
}
