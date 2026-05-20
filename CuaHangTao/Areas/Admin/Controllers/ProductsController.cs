using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using CuaHangTao.Data;
using CuaHangTao.Models;
using CuaHangTao.ViewModels;

namespace CuaHangTao.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = ApplicationDbInitializer.AdminRole)]
public class ProductsController : Controller
{
    private readonly ApplicationDbContext _context;

    public ProductsController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var products = await _context.Products
            .AsNoTracking()
            .Include(product => product.Category)
            .Include(product => product.Images)
            .OrderByDescending(product => product.CreatedAt)
            .ToListAsync();

        return View(products);
    }

    public async Task<IActionResult> Create()
    {
        await LoadCategoriesAsync();
        return View("Form", new ProductFormViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ProductFormViewModel viewModel)
    {
        var imageUrls = ParseImageUrls(viewModel.ImageUrls);
        ValidateImages(imageUrls);

        if (!ModelState.IsValid)
        {
            await LoadCategoriesAsync();
            return View("Form", viewModel);
        }

        var product = new Product
        {
            Name = viewModel.Name.Trim(),
            Description = viewModel.Description.Trim(),
            Price = viewModel.Price,
            CategoryId = viewModel.CategoryId
        };

        ApplyImages(product, imageUrls);

        _context.Products.Add(product);
        await _context.SaveChangesAsync();

        TempData["Status"] = "Đã thêm sản phẩm mới.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var product = await _context.Products
            .Include(item => item.Images.OrderBy(image => image.SortOrder))
            .FirstOrDefaultAsync(item => item.Id == id);

        if (product is null)
        {
            return NotFound();
        }

        await LoadCategoriesAsync();
        return View("Form", new ProductFormViewModel
        {
            Id = product.Id,
            Name = product.Name,
            Description = product.Description,
            Price = product.Price,
            CategoryId = product.CategoryId,
            ImageUrls = string.Join(Environment.NewLine, product.Images.OrderBy(image => image.SortOrder).Select(image => image.Url))
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, ProductFormViewModel viewModel)
    {
        if (id != viewModel.Id)
        {
            return NotFound();
        }

        var imageUrls = ParseImageUrls(viewModel.ImageUrls);
        ValidateImages(imageUrls);

        if (!ModelState.IsValid)
        {
            await LoadCategoriesAsync();
            return View("Form", viewModel);
        }

        var product = await _context.Products
            .Include(item => item.Images)
            .FirstOrDefaultAsync(item => item.Id == id);

        if (product is null)
        {
            return NotFound();
        }

        product.Name = viewModel.Name.Trim();
        product.Description = viewModel.Description.Trim();
        product.Price = viewModel.Price;
        product.CategoryId = viewModel.CategoryId;
        product.Images.Clear();
        ApplyImages(product, imageUrls);

        await _context.SaveChangesAsync();

        TempData["Status"] = "Đã cập nhật sản phẩm.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var product = await _context.Products.FindAsync(id);
        if (product is null)
        {
            return NotFound();
        }

        _context.Products.Remove(product);
        await _context.SaveChangesAsync();

        TempData["Status"] = "Đã xóa sản phẩm.";
        return RedirectToAction(nameof(Index));
    }

    private async Task LoadCategoriesAsync()
    {
        ViewBag.Categories = new SelectList(
            await _context.Categories.AsNoTracking().OrderBy(category => category.Name).ToListAsync(),
            nameof(Category.Id),
            nameof(Category.Name));
    }

    private void ValidateImages(IReadOnlyCollection<string> imageUrls)
    {
        if (!imageUrls.Any())
        {
            ModelState.AddModelError(nameof(ProductFormViewModel.ImageUrls), "Cần ít nhất một URL ảnh.");
        }
    }

    private static IReadOnlyList<string> ParseImageUrls(string imageUrls)
    {
        return imageUrls
            .Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();
    }

    private static void ApplyImages(Product product, IReadOnlyList<string> imageUrls)
    {
        for (var index = 0; index < imageUrls.Count; index++)
        {
            product.Images.Add(new ProductImage
            {
                Url = imageUrls[index],
                SortOrder = index
            });
        }
    }
}
