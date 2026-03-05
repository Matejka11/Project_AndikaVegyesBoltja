using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Projectmunka.Data;
using System.Threading.Tasks;

namespace Projectmunka.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        // A kezdõlap, ahol minden termék megjelenik
        public async Task<IActionResult> Index()
        {
            // Lekérjük a termékeket a kategóriájukkal együtt
            // Csak azokat a termékeket listázzuk, amelyek aktívak (IsActive), ha bevezetted ezt a mezõt
            var products = await _context.Products
                .Include(p => p.Category)
                .ToListAsync();

            return View(products);
        }

        // Egy konkrét termék adatlapja (Név, Fajta, Ár, Súly részletesen)
        public async Task<IActionResult> Details(int id)
        {
            if (id <= 0) return BadRequest();

            var product = await _context.Products
                .Include(p => p.Category)
                .FirstOrDefaultAsync(p => p.ProductId == id);

            if (product == null)
            {
                return NotFound();
            }

            return View(product);
        }

        // Hibaoldal kezelése
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View();
        }
        public IActionResult Contact()
        {
            ViewData["Title"] = "Kapcsolat és Információk";
            return View();
        }
    }
}