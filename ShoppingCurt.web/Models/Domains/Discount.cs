namespace ShoppingCurt.web.Models.Domains
{
    public class Discount
    {
        public Guid Id { get; set; }
        public string DiscountType { get; set; }
        public decimal Value { get; set; }

        public List<Product> Products { get; set; }
    }
}