using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ModernECommerceApp.Data;
using ModernECommerceApp.Models;
using System.Security.Claims;

namespace ModernECommerceApp.Controllers
{
    [Authorize(Roles = "Vendor")]
    public class VendorController : Controller
    {
        private readonly ApplicationDbContext _context;

        public VendorController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Dashboard()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var dashboardStats = new VendorDashboardStats
            {
                TotalProducts = await _context.Products.Where(p => p.VendorId == userId).CountAsync(),
                TotalOrders = await _context.OrderItems.Where(oi => oi.Product.VendorId == userId).Select(oi => oi.OrderId).Distinct().CountAsync(),
                TotalRevenue = await _context.OrderItems.Where(oi => oi.Product.VendorId == userId).SumAsync(oi => oi.Quantity * oi.Price),
                PendingOrders = await _context.OrderItems.Where(oi => oi.Product.VendorId == userId && oi.Order.Status == "Pending").Select(oi => oi.OrderId).Distinct().CountAsync()
            };

            return View(dashboardStats);
        }

        public async Task<IActionResult> Products()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var products = await _context.Products.Where(p => p.VendorId == userId).ToListAsync();

            return View(products);
        }

        public async Task<IActionResult> Orders()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var orderIds = await _context.OrderItems.Where(oi => oi.Product.VendorId == userId).Select(oi => oi.OrderId).Distinct().ToListAsync();

            var orders = await _context.Orders.Where(o => orderIds.Contains(o.Id)).Include(o => o.User).Include(o => o.OrderItems).ThenInclude(oi => oi.Product).OrderByDescending(o => o.OrderDate).ToListAsync();

            var vendorOrders = orders.Select(o => new VendorOrder
            {
                OrderId = o.Id,
                OrderDate = o.OrderDate,
                CustomerName = o.User.FirstName + " " + o.User.LastName,
                TotalAmount = o.OrderItems.Where(oi => oi.Product.VendorId == userId).Sum(oi => oi.Quantity * oi.Price),
                Status = o.Status,
                Items = o.OrderItems.Where(oi => oi.Product.VendorId == userId).ToList()
            }).ToList();

            return View(vendorOrders);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateOrderStatus(int orderId, string status)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            //Check if the vendor has products in this order
            var hasProductsInOrder = await _context.OrderItems.AnyAsync(oi => oi.OrderId == orderId && oi.Product.VendorId == userId);

            if (hasProductsInOrder)
            {
                var order = await _context.Orders.FindAsync(orderId);
                if (order != null)
                {
                    order.Status = status;
                    await _context.SaveChangesAsync();
                }
            }
            return RedirectToAction(nameof(Orders));
        }

        public async Task<IActionResult> SaleReport()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var orderItems = await _context.OrderItems.Where(oi => oi.Product.VendorId == userId).Include(oi => oi.Product).ToListAsync();

            var report = new VendorSalesReport
            {
                TotalSales = orderItems.Sum(oi => oi.Quantity * oi.Price),
                TotalOrders = orderItems.Select(oi => oi.OrderId).Distinct().Count(),
                TopSellingProducts = orderItems.GroupBy(oi => oi.ProductId).Select(g => new VendorTopSellingProduct
                {
                    Product = g.First().Product,
                    TotalQuantity = g.Sum(oi => oi.Quantity),
                    TotalRevenue = (int)g.Sum(oi => oi.Quantity * oi.Price)
                })
                .OrderByDescending(p => p.TotalQuantity).Take(10).ToList()
            };

            return View(report);
        }
    }

    public class VendorDashboardStats
    {
        public int TotalProducts { get; set; }
        public int TotalOrders { get; set; }
        public decimal TotalRevenue { get; set; }
        public int PendingOrders { get; set; }
    }

    public class VendorOrder
    {
        public int OrderId { get; set; }
        public DateTime OrderDate { get; set; }
        public string CustomerName { get; set; }
        public decimal TotalAmount { get; set; }
        public string Status { get; set; }
        public List<OrderItem> Items { get; set; }
    }

    public class VendorSalesReport
    {
        public decimal TotalSales { get; set; }
        public int TotalOrders { get; set; }
        public List<VendorTopSellingProduct> TopSellingProducts { get; set; }
    }

    public class VendorTopSellingProduct
    {
        public Product Product { get; set; }
        public int TotalQuantity { get; set; }
        public int TotalRevenue { get; set; }
    }
}
