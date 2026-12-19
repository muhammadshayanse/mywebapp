using Microsoft.EntityFrameworkCore;   // Entity Framework: database se baat karne ke liye
using mywebapp.Data;                    // AppDbContext isi folder me hai

namespace mywebapp
{
    public class Program
    {
        public static void Main(string[] args)
        {
            // App banane ka builder: saari settings aur services isi me add hoti hain
            var builder = WebApplication.CreateBuilder(args);

            // Database connection: appsettings.json ke "DefaultConnection" se SQL Server se connect hota hai
            builder.Services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))
            );

            // Add services to the container.
            // MVC chalu karna (Controllers + Views)
            builder.Services.AddControllersWithViews();

            // ===================== NAYA: SESSION SETUP =====================
            // Session ka kaam: login ke baad user ka naam server par yaad rakhna,
            // taake Dashboard ke navbar me "User" ki jagah asli naam dikhe.

            // Session ka data memory me rakhne ke liye zaroori hai (iske bina AddSession error deta hai)
            builder.Services.AddDistributedMemoryCache();

            builder.Services.AddSession(options =>
            {
                // 30 minute tak kuch na karein to session khatam (dobara login karna padega)
                options.IdleTimeout = TimeSpan.FromMinutes(30);

                // Session cookie ko JavaScript se padha nahi ja sakta (security ke liye)
                options.Cookie.HttpOnly = true;

                // Cookie hamesha bheji jaye, chahe cookie consent ka banner ho ya na ho
                options.Cookie.IsEssential = true;
            });
            // ================================================================

            // App ban gayi (iske baad services add nahi hoti)
            var app = builder.Build();

            // Configure the HTTP request pipeline.
            // Production me error aaye to custom error page dikhao
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();   // http ko https par bhej do
            app.UseRouting();            // URL ko controller/action se match karna

            // Session ko request me chalu karna (AddSession ke sath ye line bhi zaroori hai).
            // Isko UseAuthorization se pehle hi rakhna hai.
            app.UseSession();
            app.UseAuthorization();      // permission check


            app.MapStaticAssets();       // wwwroot ki files (css, js, images)

            // Default page: Auth controller ka Login action
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Auth}/{action=Login}/{id?}")
                .WithStaticAssets();

            app.Run();                   // app chalao
        }
    }
}