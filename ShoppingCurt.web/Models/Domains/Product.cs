namespace ShoppingCurt.web.Models.Domains
{
    public class Product
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Category { get; set; }

        public decimal OriginalPrice { get; set; }
        public Discount Discount { get; set; }
  
        public List<CartItem>  CartItems { get; set; }
    }
}
