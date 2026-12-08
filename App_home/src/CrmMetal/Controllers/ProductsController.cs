using CrmMetal.Data;
using CrmMetal.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CrmMetal.Controllers;

[Authorize]
public class ProductsController : Controller
{
    private readonly CrmDbContext _db;

    public ProductsController(CrmDbContext db) => _db = db;

    public async Task<IActionResult> Index(string? q)
    {
        var query = _db.Products.AsQueryable();
        if (!string.IsNullOrWhiteSpace(q))
        {
            var s = q.Trim();
            query = query.Where(p =>
                p.ProductName.Contains(s) ||
                p.Category.Contains(s) ||
                p.SteelGrade.Contains(s));
        }

        ViewBag.Query = q;
        return View(await query.OrderBy(p => p.ProductName).ToListAsync());
    }

    public IActionResult Create() => View("Form", new Product());

    public async Task<IActionResult> Edit(int id)
    {
        var item = await _db.Products.FindAsync(id);
        return item == null ? NotFound() : View("Form", item);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Save(Product model)
    {
        if (!ModelState.IsValid)
            return View("Form", model);

        if (model.ProductID == 0)
            _db.Products.Add(model);
        else
            _db.Products.Update(model);

        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var item = await _db.Products.FindAsync(id);
        if (item != null)
        {
            _db.Products.Remove(item);
            try
            {
                await _db.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                TempData["Error"] = "Позицию нельзя удалить, пока она входит в состав заказов.";
            }
        }

        return RedirectToAction(nameof(Index));
    }
}
