namespace Ecommercee.Models
{
    public class Order
    {
        public int OrderId { get; set; }
        public int OrderQuantity { get; set; }
        public decimal OrderTotalPrice { get; set; }

        public int CustomerId { get; set; }
        public Customer? Customer { get; set; } = new Customer();

        public Order()
        {

        }
        public List<OrderItem>? OrderItems { get; set; } = new List<OrderItem>();

    }
}
