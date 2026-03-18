using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ModernECommerceApp.Data;
using ModernECommerceApp.Models;
using System.Security.Claims;

namespace ModernECommerceApp.Controllers
{
    [Authorize]
    public class OrdersController : Controller
    {
        private readonly ApplicationDbContext _context;
        public OrdersController(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var orders = await _context.Orders
                                .Include(o => o.OrderItems)
                                .ThenInclude(oi => oi.Product)
                                .Where(o => o.UserId == userId)
                                .OrderByDescending(o => o.OrderDate)
                                .ToListAsync();

            return View(orders);
        }
        public async Task<IActionResult> Details(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var orders = await _context.Orders
                                .Include(o => o.OrderItems)
                                .ThenInclude(oi => oi.Product)
                                .Include(o => o.Payment)
                                .FirstOrDefaultAsync(o => o.Id == id && o.UserId == userId);

            if (orders == null)
            {
                return NotFound();
            }

            return View(orders);
        }

        [HttpPost]
        public async Task<IActionResult> CancelOrder(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var order = await _context.Orders.FirstOrDefaultAsync(o => o.Id == id && o.UserId == userId);

            if (order == null)
            {
                return NotFound();
            }

            //Only allow cancellation if order is still pending
            if (order.Status == "Pending" || order.Status == "Processing")
            {
                order.Status = "Cancelled";
                await _context.SaveChangesAsync();

                //If payment was made, initiate refund process
                if (order.Payment != null && order.Payment.Status == "Completed")
                {
                    //TODO : Implement refund logic with payment gateway
                    //For now, just mark payment as refunded
                    order.Payment.Status = "Refunded";
                    await _context.SaveChangesAsync();
                }
            }
            return RedirectToAction(nameof(Details), new { id });
        }

        [HttpPost]
        public async Task<IActionResult> RequestReturn(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var order = await _context.Orders.FirstOrDefaultAsync(o => o.Id == id && o.UserId == userId);

            if (order == null)
            {
                return NotFound();
            }

            //Only allow return request for delivered orders within 30 days
            if (order.Status == "Delivered" || order.OrderDate.AddDays(30) >= DateTime.UtcNow)
            {
                order.Status = "Return Requested";
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Details), new { id });
        }

    }
}
