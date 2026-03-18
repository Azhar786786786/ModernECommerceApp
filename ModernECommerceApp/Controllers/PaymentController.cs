using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ModernECommerceApp.Data;
using ModernECommerceApp.Models;
using System.Security.Claims;

namespace ModernECommerceApp.Controllers
{
    [Authorize]
    public class PaymentController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _configuration;

        public PaymentController(ApplicationDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        [HttpPost]
        public async Task<IActionResult> CreatePayment(int orderId)
        {
            var order = await _context.Orders.FirstOrDefaultAsync(o => o.Id == orderId && o.UserId == User.FindFirstValue(ClaimTypes.NameIdentifier));
            if (order == null)
            {
                return NotFound();
            }

            //For now, we'll simulate payment processing without Razorpay integretation
            //In a real application, you would integrate with Razorpay here

            //Simulate payment processing
            await Task.Delay(2000); //Simulate processing time

            //Payment successfull
            order.Status = "Paid";

            //Create payment record
            var payment = new Payment
            {
                OrderId = order.Id,
                PaymentDate = DateTime.UtcNow,
                Amount = (int)order.TotalAmount,
                PaymentMethod = "Simulated Payment",
                TransactionId = Guid.NewGuid().ToString(),
                Status = "Completed"
            };

            _context.Payments.Add(payment);
            await _context.SaveChangesAsync();

            return RedirectToAction("PaymentSuccess", new { orderId = order.Id });
        }

        [HttpPost]
        public async Task<IActionResult> VerifyPayment(int orderId)
        {
            var order = await _context.Orders.FirstOrDefaultAsync(o => o.Id == orderId && o.UserId == User.FindFirstValue(ClaimTypes.NameIdentifier));
            if (order == null)
            {
                return NotFound();
            }

            //Simulate payment verification
            await Task.Delay(2000); //Simulate processing time

            //Payment successfull
            order.Status = "Paid";

            //Create payment record
            var payment = new Payment
            {
                OrderId = order.Id,
                PaymentDate = DateTime.UtcNow,
                Amount = (int)order.TotalAmount,
                PaymentMethod = "Simulated Payment",
                TransactionId = Guid.NewGuid().ToString(),
                Status = "Completed"
            };

            _context.Payments.Add(payment);
            await _context.SaveChangesAsync();

            return RedirectToAction("PaymentSuccess", new { orderId = order.Id });
        }


        public async Task<IActionResult> PaymentSuccess(int orderId)
        {
            var order = await _context.Orders.Include(o => o.OrderItems).ThenInclude(oi => oi.Product).FirstOrDefaultAsync(o => o.Id == orderId && o.UserId == User.FindFirstValue(ClaimTypes.NameIdentifier));
            if (order == null)
            {
                return NotFound();
            }

            return View(order);
        }

        public IActionResult PaymentFailed(int orderId)
        {
            ViewBag.OrderId = orderId;
            return View();
        }

        [HttpGet]
        public IActionResult ProcessPayment(int orderId)
        {
            ViewBag.OrderId = orderId;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> ProcessPayment(int orderId, string paymentMethod)
        {
            var order = await _context.Orders.FirstOrDefaultAsync(o => o.Id == orderId && o.UserId == User.FindFirstValue(ClaimTypes.NameIdentifier));
            if (order == null)
            {
                return NotFound();
            }

            //Simulate payment processing
            await Task.Delay(2000); //Simulate processing time

            //Payment successfull
            order.Status = "Paid";

            //Create payment record
            var payment = new Payment
            {
                OrderId = order.Id,
                PaymentDate = DateTime.UtcNow,
                Amount = (int)order.TotalAmount,
                PaymentMethod = paymentMethod,
                TransactionId = Guid.NewGuid().ToString(),
                Status = "Completed"
            };

            _context.Payments.Add(payment);
            await _context.SaveChangesAsync();

            return RedirectToAction("PaymentSuccess", new { orderId = order.Id });
        }
    }
}
