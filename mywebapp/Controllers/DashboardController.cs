// =====================================================
// FILE: Controllers/DashboardController.cs
// Dashboard ke tamam pages isi ek controller se khulte hain.
// Har page ka apna section hai.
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
        // DATABASE CONNECTION
        // Tamam sections isi context se database use karte hain.
        // =====================================================

        private readonly AppDbContext _context;

        public DashboardController(AppDbContext context)
        {
            _context = context;
        }


        // =====================================================
        // 1. OVERVIEW SECTION
        // URL: /Dashboard/Index     View: Index.cshtml
        // =====================================================

        public IActionResult Index()
        {
            return View();
        }


        // =====================================================
        // 2. PRODUCTS SECTION
        // URL: /Dashboard/Products  View: Products.cshtml
        // =====================================================

        public async Task<IActionResult> Products()
        {
            // Database se tamam products retrieve karo
            var list = await _context.Products.Select(p => new ProductDto
            {
                ProductId = p.ProductId,
                ProductName = p.ProductName,
                ProductDescription = p.ProductDescription,
                ProductPrice = p.ProductPrice,
                ProductVariation = p.ProductVariation
            }).ToListAsync();

            // Products ka data Products.cshtml ko bhejo
            return View(list);
        }


        // =====================================================
        // 3. CATEGORIES SECTION
        // URL: /Dashboard/Categories  View: Categories.cshtml
        // =====================================================

        public IActionResult Categories()
        {
            return View();
        }


        // =====================================================
        // 4. ORDERS SECTION
        // URL: /Dashboard/Orders      View: Orders.cshtml
        // =====================================================

        public IActionResult Orders()
        {
            return View();
        }


        // =====================================================
        // 5. CUSTOMERS SECTION
        // URL: /Dashboard/Customers   View: Customers.cshtml
        // =====================================================

        public IActionResult Customers()
        {
            return View();
        }


        // =====================================================
        // 6. REVENUE SECTION
        // URL: /Dashboard/Revenue     View: Revenue.cshtml
        // =====================================================

        public IActionResult Revenue()
        {
            return View();
        }


        // =====================================================
        // 7. USERS SECTION
        // URL: /Dashboard/Users       View: Users.cshtml
        // =====================================================

        // Registered users ki list dikhane ke liye
        public async Task<IActionResult> Users()
        {
            // Database se tamam users retrieve karo
            var users = await _context.Users.ToListAsync();

            // Users ka data Users.cshtml ko bhejo
            return View(users);
        }

        // User ko database se delete karne ke liye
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

                return RedirectToAction(nameof(Users));
            }

            // Selected user ko delete karo
            _context.Users.Remove(user);

            // Database mein changes save karo
            await _context.SaveChangesAsync();

            // Successful deletion message
            TempData["Message"] = "User deleted successfully.";

            // Users page par wapas jao
            return RedirectToAction(nameof(Users));
        }
    }
}