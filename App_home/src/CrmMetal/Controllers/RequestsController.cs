using CrmMetal.Data;
using CrmMetal.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CrmMetal.Controllers;

[Authorize]
public class RequestsController : Controller
{
    private readonly CrmDbContext _db;

    public RequestsController(CrmDbContext db) => _db = db;

    public async Task<IActionResult> Index(string? q)
    {
        var query = _db.Requests.Include(r => r.Client).Include(r => r.User).AsQueryable();
        if (!string.IsNullOrWhiteSpace(q))
        {
            var s = q.Trim();
            query = query.Where(r =>
                (r.Client != null && r.Client.CompanyName.Contains(s)) ||
                (r.User != null && r.User.FullName.Contains(s)) ||
                r.Status.Contains(s) ||
                r.Description.Contains(s));
        }

        ViewBag.Query = q;
        return View(await query.OrderByDescending(r => r.RequestID).ToListAsync());
    }

    public async Task<IActionResult> Create()
    {
        await LoadLists();
        return View("Form", new Request { RequestDate = DateTime.Today, Status = Catalogs.RequestStatuses[0] });
    }

    public async Task<IActionResult> Edit(int id)
    {
        var item = await _db.Requests.FindAsync(id);
        if (item == null)
            return NotFound();
        await LoadLists();
        return View("Form", item);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Save(Request model)
    {
        if (!Catalogs.RequestStatuses.Contains(model.Status))
            ModelState.AddModelError(nameof(model.Status), "Выберите статус из справочника");

        if (!ModelState.IsValid)
        {
            await LoadLists();
            return View("Form", model);
        }

        if (model.RequestID == 0)
            _db.Requests.Add(model);
        else
            _db.Requests.Update(model);

        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var item = await _db.Requests.FindAsync(id);
        if (item != null)
        {
            _db.Requests.Remove(item);
            try
            {
                await _db.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                TempData["Error"] = "Заявку нельзя удалить, пока по ней оформлены заказы.";
            }
        }

        return RedirectToAction(nameof(Index));
    }

    private async Task LoadLists()
    {
        ViewBag.Clients = await _db.Clients.OrderBy(c => c.CompanyName).ToListAsync();
        ViewBag.Users = await _db.Users.OrderBy(u => u.FullName).ToListAsync();
        ViewBag.Statuses = Catalogs.RequestStatuses;
    }
}
