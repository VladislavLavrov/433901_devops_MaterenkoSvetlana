using CrmMetal.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CrmMetal.Controllers;

[Authorize]
public class HomeController : Controller
{
    private readonly CrmDbContext _db;

    public HomeController(CrmDbContext db) => _db = db;

    public async Task<IActionResult> Index()
    {
        ViewBag.Clients = await _db.Clients.CountAsync();
        ViewBag.Requests = await _db.Requests.CountAsync();
        ViewBag.Orders = await _db.Orders.CountAsync();
        ViewBag.Tasks = await _db.Tasks.CountAsync();
        var latest = await _db.Requests
            .Include(r => r.Client)
            .Include(r => r.User)
            .OrderByDescending(r => r.RequestID)
            .Take(8)
            .ToListAsync();
        return View(latest);
    }

    [AllowAnonymous]
    public IActionResult Error() => View();
}
