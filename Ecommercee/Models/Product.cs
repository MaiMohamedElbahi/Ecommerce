namespace Ecommercee.Models
{
    public class Product
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public decimal ProductPrice { get; set; }
        public string ProductDescription { get; set; }
        public int ProductQuantity { get; set; }

        public Product()
        {

        }
        public List<OrderItem>? OrderItems { get; set; } = new List<OrderItem>();

    }
}
