using CrmMetal.Data;
using CrmMetal.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CrmMetal.Controllers;

[Authorize]
public class WorkTasksController : Controller
{
    private readonly CrmDbContext _db;

    public WorkTasksController(CrmDbContext db) => _db = db;

    public async Task<IActionResult> Index(string? q)
    {
        var query = _db.Tasks.Include(t => t.User).Include(t => t.Order).Include(t => t.Status).AsQueryable();
        if (!string.IsNullOrWhiteSpace(q))
        {
            var s = q.Trim();
            query = query.Where(t =>
                t.TaskName.Contains(s) ||
                (t.User != null && t.User.FullName.Contains(s)) ||
                (t.Order != null && t.Order.OrderNumber.Contains(s)) ||
                (t.Status != null && t.Status.StatusName.Contains(s)));
        }

        ViewBag.Query = q;
        return View(await query.OrderBy(t => t.Deadline).ToListAsync());
    }

    public async Task<IActionResult> Create()
    {
        await LoadLists();
        return View("Form", new WorkTask { Deadline = DateTime.Today });
    }

    public async Task<IActionResult> Edit(int id)
    {
        var item = await _db.Tasks.FindAsync(id);
        if (item == null)
            return NotFound();
        await LoadLists();
        return View("Form", item);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Save(WorkTask model)
    {
        if (!ModelState.IsValid)
        {
            await LoadLists();
            return View("Form", model);
        }

        if (model.TaskID == 0)
            _db.Tasks.Add(model);
        else
            _db.Tasks.Update(model);

        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var item = await _db.Tasks.FindAsync(id);
        if (item != null)
        {
            _db.Tasks.Remove(item);
            await _db.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }

    private async Task LoadLists()
    {
        ViewBag.Users = await _db.Users.OrderBy(u => u.FullName).ToListAsync();
        ViewBag.Orders = await _db.Orders.OrderByDescending(o => o.OrderID).ToListAsync();
        ViewBag.Statuses = await _db.TaskStatuses.OrderBy(s => s.StatusID).ToListAsync();
    }
}
