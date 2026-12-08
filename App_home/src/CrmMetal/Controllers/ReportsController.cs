using CrmMetal.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CrmMetal.Controllers;

[Authorize]
public class ReportsController : Controller
{
    private readonly CrmDbContext _db;

    public ReportsController(CrmDbContext db) => _db = db;

    public async Task<IActionResult> Index()
    {
        ViewBag.Clients = await _db.Clients.CountAsync();
        ViewBag.Requests = await _db.Requests.CountAsync();
        ViewBag.Orders = await _db.Orders.CountAsync();
        ViewBag.Tasks = await _db.Tasks.CountAsync();
        ViewBag.Products = await _db.Products.CountAsync();
        ViewBag.Services = await _db.Services.CountAsync();
        return View();
    }
}
