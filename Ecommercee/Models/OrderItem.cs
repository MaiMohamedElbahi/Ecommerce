namespace Ecommercee.Models
{
    public class OrderItem
    {
        public int OrderItemId { get; set; }
        public int OrderId { get; set; }
        public int ProductId { get; set; }
        public int Quantity { get; set; }

        public OrderItem()
        {

        }
        public Order? Order { get; set; } = new Order();
        public Product? Product { get; set; } = new Product();

    }
}
