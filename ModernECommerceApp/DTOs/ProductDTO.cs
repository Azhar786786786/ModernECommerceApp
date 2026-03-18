using System.ComponentModel.DataAnnotations;

namespace ModernECommerceApp.DTOs
{
    public class ProductDTO
    {
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
        public string Description { get; set; }
        [Required]
        [Range(0.01, int.MaxValue)]
        public decimal? Price { get; set; }
        public decimal? DiscountPrice { get; set; }
        //public int DiscountPrice { get; set; }
        [Required]
        public int StockQuantity { get; set; }
        public string ImageUrl { get; set; }
        [Required]
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }
        public string VendorId { get; set; }
        public string VendorName { get; set; }
        public bool IsActive { get; set; }
    }
}
