using SharedLists;

namespace OrderService.Models
{
    public class Order
    {
        public int OrderId { get; set; }
        public int UserId { get; set; }
        public List<OrderItem> Items { get; set; }
    }
}
