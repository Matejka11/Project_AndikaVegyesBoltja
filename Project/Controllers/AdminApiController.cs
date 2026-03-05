using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Projectmunka.Data;
using Projectmunka.Models;

[Route("api/[controller]")]
[ApiController]
public class AdminApi : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private const string AdminEmail = "czikoramate307@gmail.com";

    public AdminApi(ApplicationDbContext context) { _context = context; }

    // --- TERMÉKEK KEZELÉSE ---
    [HttpPost("products")]
    public async Task<IActionResult> AddProduct(Product p)
    {
        _context.Products.Add(p);
        await _context.SaveChangesAsync();
        return Ok(p);
    }

    [HttpDelete("products/{id}")]
    public async Task<IActionResult> DeleteProduct(int id)
    {
        var p = await _context.Products.FindAsync(id);
        if (p == null) return NotFound();
        _context.Products.Remove(p);
        await _context.SaveChangesAsync();
        return Ok("Törölve");
    }

    // --- RENDELÉSEK ÉS STÁTUSZ ---
    [HttpGet("orders")]
    public async Task<IActionResult> GetAllOrders()
    {
        // Csak az admin látja az összeset
        if (User.Identity?.Name != AdminEmail) return Forbid("Nincs jogosultságod.");

        var orders = await _context.Orders
            .Include(o => o.User)
            .Include(o => o.OrderItems)
            .ToListAsync();
        return Ok(orders);
    }

    [HttpPatch("orders/{id}/status")]
    public async Task<IActionResult> UpdateOrderStatus(int id, [FromBody] string newStatus)
    {
        if (User.Identity?.Name != AdminEmail) return Forbid();

        var order = await _context.Orders.FindAsync(id);
        if (order == null) return NotFound();

        order.OrderStatus = newStatus; // Pl: "Shipped", "Cancelled"
        await _context.SaveChangesAsync();
        return Ok($"Rendelés #{id} frissítve: {newStatus}");
    }
}