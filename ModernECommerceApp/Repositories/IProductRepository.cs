using ModernECommerceApp.Data;
using ModernECommerceApp.Models;

namespace ModernECommerceApp.Repositories
{
    public interface IProductRepository : IRepository<Product>
    {
        //IQueryable<Product> GetAll();
        Task<IEnumerable<Product>> GetProductsByCategoryAsync(int categoryId);
        Task<IEnumerable<Product>> SearchProductsAsync(string searchTerm);
        Task<IEnumerable<Product>> GetFeaturedProductsAsync(int count);
        Task<IEnumerable<Product>> GetProductsByVendorAsync(string vendorId);
    }
}
