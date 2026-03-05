using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using Projectmunka.Data;
using Projectmunka.Models;


namespace Projectmunka.Controllers
{
    [Authorize] // Csak bejelentkezett felhasználóknak
    public class OrderController : Controller
    {
        private readonly ApplicationDbContext _context;

        public OrderController(ApplicationDbContext context)
        {
            _context = context;
        }

        // --- RENDELÉSEK LISTÁZÁSA ---
        public async Task<IActionResult> Index()
        {
            // Ha Admin, lát mindent, ha sima User, csak a sajátját
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            IQueryable<Order> ordersQuery = _context.Orders
                .Include(o => o.User)
                .OrderByDescending(o => o.OrderDate);

            if (!User.IsInRole("Admin"))
            {
                ordersQuery = ordersQuery.Where(o => o.UserId == userId);
            }

            return View(await ordersQuery.ToListAsync());
        }

        // --- RENDELÉS RÉSZLETEI ---
        public async Task<IActionResult> Details(int id)
        {
            var order = await _context.Orders
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
                .Include(o => o.User)
                .FirstOrDefaultAsync(m => m.OrderId == id);

            if (order == null) return NotFound();

            // Biztonság: Ne nézhesse meg más rendelését, ha nem Admin
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!User.IsInRole("Admin") && order.UserId != userId)
            {
                return Forbid();
            }

            return View(order);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(string shippingAddress, string city, string postalCode, string country)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            // 1. Lekérjük a felhasználó kosarát a tételekkel együtt
            var cart = await _context.Carts
                .Include(c => c.CartItems)
                .ThenInclude(ci => ci.Product)
                .FirstOrDefaultAsync(c => c.UserId == userId);

            if (cart == null || !cart.CartItems.Any())
            {
                return RedirectToAction("Index", "Cart");
            }

            // 2. Létrehozzuk az új Order objektumot a kosár alapján
            var order = new Order
            {
                UserId = userId,
                OrderDate = DateTime.Now,
                TotalAmount = cart.CartItems.Sum(item => item.UnitPrice * item.Quantity),
                OrderStatus = "Pending",
                ShippingAddress = shippingAddress,
                City = city,
                PostalCode = postalCode,
                Country = country
            };

            _context.Orders.Add(order);
            await _context.SaveChangesAsync(); // Elmentjük, hogy kapjon OrderId-t

            // 3. Átmásoljuk a kosár tételeit a rendelés tételei közé
            foreach (var item in cart.CartItems)
            {
                var orderItem = new OrderItem
                {
                    OrderId = order.OrderId,
                    ProductId = item.ProductId,
                    ProductName = item.Product.Name,
                    Quantity = item.Quantity,
                    UnitPrice = item.UnitPrice,
                    Discount = 0
                };
                _context.OrderItems.Add(orderItem);
            }

            // 4. Kiürítjük a kosarat
            _context.CartItems.RemoveRange(cart.CartItems);
            await _context.SaveChangesAsync();

            // 5. Átirányítunk a rendelés részleteire vagy a listára
            return RedirectToAction(nameof(Index));
        }
    }
}