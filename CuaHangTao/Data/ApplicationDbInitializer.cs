using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using CuaHangTao.Models;

namespace CuaHangTao.Data;

public static class ApplicationDbInitializer
{
    public const string AdminRole = "Admin";
    public const string AdminEmail = "admin@cuahangtao.local";
    public const string AdminPassword = "Admin123";

    public static async Task SeedAsync(IServiceProvider services)
    {
        var context = services.GetRequiredService<ApplicationDbContext>();
        await context.Database.MigrateAsync();

        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = services.GetRequiredService<UserManager<IdentityUser>>();

        if (!await roleManager.RoleExistsAsync(AdminRole))
        {
            await roleManager.CreateAsync(new IdentityRole(AdminRole));
        }

        var admin = await userManager.FindByEmailAsync(AdminEmail);
        if (admin is null)
        {
            admin = new IdentityUser
            {
                UserName = AdminEmail,
                Email = AdminEmail,
                EmailConfirmed = true
            };

            await userManager.CreateAsync(admin, AdminPassword);
        }

        if (!await userManager.IsInRoleAsync(admin, AdminRole))
        {
            await userManager.AddToRoleAsync(admin, AdminRole);
        }

        if (!await context.Categories.AnyAsync())
        {
            context.Categories.AddRange(
                new Category { Name = "Mac", Slug = "mac", Description = "Máy Mac cho công việc sáng tạo và học tập." },
                new Category { Name = "iPhone", Slug = "iphone", Description = "Điện thoại iPhone mới và nổi bật." },
                new Category { Name = "iPad", Slug = "ipad", Description = "iPad linh hoạt cho ghi chú, thiết kế và giải trí." },
                new Category { Name = "Apple Watch", Slug = "apple-watch", Description = "Đồng hồ thông minh cho sức khỏe và kết nối." },
                new Category { Name = "AirPods", Slug = "airpods", Description = "Tai nghe không dây cho âm thanh hằng ngày." });
            await context.SaveChangesAsync();
        }

        await RemoveLegacySeedProductsAsync(context);
    }

    private static async Task RemoveLegacySeedProductsAsync(ApplicationDbContext context)
    {
        var seedProductNames = new[]
        {
            "MacBook Air 13 M3",
            "iPhone 15 Pro",
            "iPad Air 11",
            "Apple Watch Series 9",
            "AirPods Pro 2"
        };

        var products = await context.Products
            .Include(product => product.Images)
            .Where(product => seedProductNames.Contains(product.Name))
            .ToListAsync();

        if (products.Any())
        {
            context.Products.RemoveRange(products);
            await context.SaveChangesAsync();
        }
    }
}
