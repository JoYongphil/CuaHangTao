using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CuaHangTao.Data;
using CuaHangTao.Models;
using CuaHangTao.ViewModels;

namespace CuaHangTao.Controllers;

public class HomeController : Controller
{
    private const int PageSize = 6;
    private readonly ApplicationDbContext _context;

    public HomeController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(string? search, int? categoryId, string? categorySlug, string sort = "newest", int page = 1)
    {
        page = Math.Max(page, 1);
        var categories = await _context.Categories.AsNoTracking().OrderBy(category => category.Name).ToListAsync();

        if (!categoryId.HasValue && !string.IsNullOrWhiteSpace(categorySlug))
        {
            categoryId = categories
                .FirstOrDefault(category => category.Slug.Equals(categorySlug, StringComparison.OrdinalIgnoreCase))
                ?.Id;
        }

        var query = _context.Products
            .AsNoTracking()
            .Include(product => product.Category)
            .Include(product => product.Images)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(product =>
                product.Name.Contains(search) ||
                product.Description.Contains(search));
        }

        if (categoryId.HasValue)
        {
            query = query.Where(product => product.CategoryId == categoryId.Value);
        }

        query = sort switch
        {
            "price_asc" => query.OrderBy(product => product.Price),
            "price_desc" => query.OrderByDescending(product => product.Price),
            "name" => query.OrderBy(product => product.Name),
            _ => query.OrderByDescending(product => product.CreatedAt)
        };

        var totalProducts = await query.CountAsync();
        var totalPages = Math.Max(1, (int)Math.Ceiling(totalProducts / (double)PageSize));
        page = Math.Min(page, totalPages);

        var viewModel = new ProductListViewModel
        {
            Products = await query
                .Skip((page - 1) * PageSize)
                .Take(PageSize)
                .ToListAsync(),
            Categories = categories,
            Search = search,
            CategoryId = categoryId,
            CategorySlug = categorySlug,
            Sort = sort,
            Page = page,
            TotalPages = totalPages,
            TotalProducts = totalProducts
        };

        return View(viewModel);
    }

    public async Task<IActionResult> Details(int id)
    {
        var product = await _context.Products
            .AsNoTracking()
            .Include(item => item.Category)
            .Include(item => item.Images.OrderBy(image => image.SortOrder))
            .FirstOrDefaultAsync(item => item.Id == id);

        if (product is null)
        {
            return NotFound();
        }

        return View(product);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
