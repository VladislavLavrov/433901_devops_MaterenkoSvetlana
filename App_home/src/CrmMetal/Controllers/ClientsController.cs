using CrmMetal.Data;
using CrmMetal.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CrmMetal.Controllers;

[Authorize]
public class ClientsController : Controller
{
    private readonly CrmDbContext _db;

    public ClientsController(CrmDbContext db) => _db = db;

    public async Task<IActionResult> Index(string? q)
    {
        var query = _db.Clients.AsQueryable();
        if (!string.IsNullOrWhiteSpace(q))
        {
            var s = q.Trim();
            query = query.Where(c =>
                c.CompanyName.Contains(s) ||
                c.ContactPerson.Contains(s) ||
                c.Phone.Contains(s) ||
                c.Email.Contains(s));
        }

        ViewBag.Query = q;
        return View(await query.OrderBy(c => c.CompanyName).ToListAsync());
    }

    public IActionResult Create() => View("Form", new Client());

    public async Task<IActionResult> Edit(int id)
    {
        var item = await _db.Clients.FindAsync(id);
        return item == null ? NotFound() : View("Form", item);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Save(Client model)
    {
        if (!ModelState.IsValid)
            return View("Form", model);

        if (model.ClientID == 0)
            _db.Clients.Add(model);
        else
            _db.Clients.Update(model);

        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var item = await _db.Clients.FindAsync(id);
        if (item != null)
        {
            _db.Clients.Remove(item);
            try
            {
                await _db.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                TempData["Error"] = "Клиента нельзя удалить, пока с ним связаны заявки.";
            }
        }

        return RedirectToAction(nameof(Index));
    }
}
