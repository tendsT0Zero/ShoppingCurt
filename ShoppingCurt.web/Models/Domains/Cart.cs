namespace ShoppingCurt.web.Models.Domains
{
    public class Cart
    {
        public Guid Id { get; set; }
        public List<CartItem>? Items { get; set; }

        public decimal ? TotallBill {
            get {

                return Items.Sum(item => item.Product.OriginalPrice * item.Quantity);

            }
        }
    }
}
