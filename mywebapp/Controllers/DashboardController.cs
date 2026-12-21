
// =====================================================
// 1. NAMESPACES
// =====================================================

// MVC Controller aur IActionResult ke liye
using Microsoft.AspNetCore.Mvc;

// Database se data retrieve karne ke liye
using Microsoft.EntityFrameworkCore;

// AppDbContext database connection ke liye
using mywebapp.Data;
using mywebapp.Dto;


namespace mywebapp.Controllers
{
    public class DashboardController : Controller
    {
        // =====================================================
        // 2. DATABASE CONNECTION
        // Dashboard aur Users dono ke database operations
        // isi context ke through honge.
        // =====================================================

        private readonly AppDbContext _context;

        public DashboardController(AppDbContext context)
        {
            _context = context;
        }


        // =====================================================
        // 3. DASHBOARD SECTION
        // Dashboard ka main page open karne ke liye.
        // =====================================================

        public async Task<IActionResult> Index()
        {

            var list = await _context.Products.Select(p => new ProductDto
            {
                ProductId = p.ProductId,
                ProductName = p.ProductName,
                ProductDescription = p.ProductDescription,
                ProductPrice = p.ProductPrice,
                ProductVariation = p.ProductVariation
            }).ToListAsync();

            ViewData["Title"] = "Dashboard";

            // Database se tamam users retrieve karo
            var users = await _context.Users.ToListAsync();

            // Users ka data Dashboard/Index.cshtml ko bhejo
            return View(users);
        }


        // =====================================================
        // 4. USERS SECTION
        // Registered users ko database se delete karne ke liye.
        // =====================================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            // ID ke through selected user find karo
            var user = await _context.Users.FindAsync(id);

            // User nahi mila to error message show karo
            if (user == null)
            {
                TempData["Error"] = "User not found.";

                return Redirect("/Dashboard/Index#users");
            }

            // Selected user ko delete karo
            _context.Users.Remove(user);

            // Database mein changes save karo
            await _context.SaveChangesAsync();

            // Successful deletion message
            TempData["Message"] = "User deleted successfully.";

            // Users section par wapas jao
            return Redirect("/Dashboard/Index#users");
        }

    }
}
