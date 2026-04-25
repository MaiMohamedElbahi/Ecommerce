namespace Ecommercee.Models
{
    public class Customer
    {
        public int CustomerId { get; set; }
        public string CustomerName { get; set; }
        public string CustomerEmail { get; set; }

        public Customer()
        {

        }
        public List<Order>? Orders { get; set; } = new List<Order>();

    }
}
