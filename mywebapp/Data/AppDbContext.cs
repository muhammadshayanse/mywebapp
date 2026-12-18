using Microsoft.EntityFrameworkCore;
using mywebapp.Models;

namespace mywebapp.Data
{
    public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
    {
        public DbSet<Users> Users { get; set; } = null!;
        public DbSet<Product> Products { get; set; } = null!;
    }
}
