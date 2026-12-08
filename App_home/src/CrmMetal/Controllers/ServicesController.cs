using CrmMetal.Data;
using CrmMetal.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CrmMetal.Controllers;

[Authorize]
public class ServicesController : Controller
{
    private readonly CrmDbContext _db;

    public ServicesController(CrmDbContext db) => _db = db;

    public async Task<IActionResult> Index(string? q)
    {
        var query = _db.Services.AsQueryable();
        if (!string.IsNullOrWhiteSpace(q))
        {
            var s = q.Trim();
            query = query.Where(x => x.ServiceName.Contains(s));
        }

        ViewBag.Query = q;
        return View(await query.OrderBy(x => x.ServiceName).ToListAsync());
    }

    public IActionResult Create() => View("Form", new ServiceItem());

    public async Task<IActionResult> Edit(int id)
    {
        var item = await _db.Services.FindAsync(id);
        return item == null ? NotFound() : View("Form", item);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Save(ServiceItem model)
    {
        if (!ModelState.IsValid)
            return View("Form", model);

        if (model.ServiceID == 0)
            _db.Services.Add(model);
        else
            _db.Services.Update(model);

        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var item = await _db.Services.FindAsync(id);
        if (item != null)
        {
            _db.Services.Remove(item);
            try
            {
                await _db.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                TempData["Error"] = "Услугу нельзя удалить, пока она указана в заказах.";
            }
        }

        return RedirectToAction(nameof(Index));
    }
}
