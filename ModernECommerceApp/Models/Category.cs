using System.Net.Http.Headers;

namespace ModernECommerceApp.Models
{
    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string ImageUrl { get; set; }
        public bool IsActive { get; set; } = true;

        //Navigate property
        public virtual ICollection<Product> Product { get; set; }

    }
}
