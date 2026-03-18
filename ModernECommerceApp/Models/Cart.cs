namespace ModernECommerceApp.Models
{
    public class Cart
    {
        public int Id { get; set; }
        public string UserId { get; set; }
        public virtual ApplicationUser User { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        //Navigate property
        public virtual ICollection<CartItem> CartItems { get; set; }

        public decimal TotalPrice
        {
            get
            {
                decimal total = 0;
                if (CartItems != null)
                {
                    foreach (var item in CartItems)
                    {
                        var price = item.Product.DiscountPrice ?? item.Product.Price;
                        total += item.Quantity * price;//(item.Product.DiscountPrice ?? item.Product.Price);
                    }
                }
                return total;
            }
            //set { }
        }


    }
}
