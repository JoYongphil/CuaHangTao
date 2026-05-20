using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CuaHangTao.Data;

namespace CuaHangTao.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = ApplicationDbInitializer.AdminRole)]
public class DashboardController : Controller
{
    private readonly ApplicationDbContext _context;

    public DashboardController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        ViewBag.ProductCount = await _context.Products.CountAsync();
        ViewBag.CategoryCount = await _context.Categories.CountAsync();
        ViewBag.ImageCount = await _context.ProductImages.CountAsync();

        return View();
    }
}
