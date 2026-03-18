using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ModernECommerceApp.Data;
using System.Security.Claims;

namespace ModernECommerceApp.ViewComponents
{
    public class CartItemCountViewComponent : ViewComponent
    {
        private readonly ApplicationDbContext _context;

        public CartItemCountViewComponent(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var userId = UserClaimsPrincipal.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
            {
                return Content("0");
            }

            var cart = await _context
                            .Carts
                            .Include(c => c.CartItems)
                            .FirstOrDefaultAsync(c => c.UserId == userId);

            var count = cart?.CartItems.Sum(ci => ci.Quantity) ?? 0;
            return Content(count.ToString());
        }
    }
}
