using CrmMetal.Data;
using CrmMetal.Models;
using CrmMetal.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CrmMetal.Controllers;

[Authorize]
public class OrdersController : Controller
{
    private readonly CrmDbContext _db;

    public OrdersController(CrmDbContext db) => _db = db;

    public async Task<IActionResult> Index(string? q)
    {
        var query = _db.Orders.Include(o => o.Request).ThenInclude(r => r!.Client).AsQueryable();
        if (!string.IsNullOrWhiteSpace(q))
        {
            var s = q.Trim();
            query = query.Where(o =>
                o.OrderNumber.Contains(s) ||
                o.Status.Contains(s) ||
                (o.Request != null && o.Request.Client != null && o.Request.Client.CompanyName.Contains(s)));
        }

        ViewBag.Query = q;
        return View(await query.OrderByDescending(o => o.OrderID).ToListAsync());
    }

    public async Task<IActionResult> Create()
    {
        await LoadLists();
        return View("Form", new CustomerOrder
        {
            OrderDate = DateTime.Today,
            PlannedDate = DateTime.Today.AddDays(7),
            Status = Catalogs.OrderStatuses[0],
            OrderNumber = "ЗК-"
        });
    }

    public async Task<IActionResult> Edit(int id)
    {
        var order = await LoadOrder(id);
        if (order == null)
            return NotFound();
        await LoadLists();
        return View(order);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Save(CustomerOrder model)
    {
        if (!Catalogs.OrderStatuses.Contains(model.Status))
            ModelState.AddModelError(nameof(model.Status), "Выберите статус из справочника");

        if (!ModelState.IsValid)
        {
            await LoadLists();
            return model.OrderID == 0 ? View("Form", model) : View("Edit", await LoadOrder(model.OrderID) ?? model);
        }

        if (model.OrderID == 0)
        {
            model.TotalCost = 0;
            _db.Orders.Add(model);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Edit), new { id = model.OrderID });
        }

        var existing = await _db.Orders.FindAsync(model.OrderID);
        if (existing == null)
            return NotFound();

        existing.RequestID = model.RequestID;
        existing.OrderNumber = model.OrderNumber;
        existing.OrderDate = model.OrderDate;
        existing.PlannedDate = model.PlannedDate;
        existing.Status = model.Status;
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Edit), new { id = existing.OrderID });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddItem(int orderId, int productId, decimal quantity, decimal price)
    {
        if (quantity <= 0 || price < 0)
        {
            TempData["Error"] = "Количество продукции должно быть больше нуля, цена не может быть отрицательной.";
            return RedirectToAction(nameof(Edit), new { id = orderId });
        }

        _db.OrderItems.Add(new OrderItem
        {
            OrderID = orderId,
            ProductID = productId,
            Quantity = quantity,
            Price = price
        });
        await _db.SaveChangesAsync();
        await Recalculate(orderId);
        return RedirectToAction(nameof(Edit), new { id = orderId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteItem(int id, int orderId)
    {
        var item = await _db.OrderItems.FindAsync(id);
        if (item != null)
        {
            _db.OrderItems.Remove(item);
            await _db.SaveChangesAsync();
            await Recalculate(orderId);
        }

        return RedirectToAction(nameof(Edit), new { id = orderId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddService(int orderId, int serviceId, int quantity, decimal price)
    {
        if (quantity <= 0 || price < 0)
        {
            TempData["Error"] = "Количество услуги должно быть больше нуля, цена не может быть отрицательной.";
            return RedirectToAction(nameof(Edit), new { id = orderId });
        }

        _db.OrderServices.Add(new OrderServiceLine
        {
            OrderID = orderId,
            ServiceID = serviceId,
            Quantity = quantity,
            Price = price
        });
        await _db.SaveChangesAsync();
        await Recalculate(orderId);
        return RedirectToAction(nameof(Edit), new { id = orderId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteService(int id, int orderId)
    {
        var line = await _db.OrderServices.FindAsync(id);
        if (line != null)
        {
            _db.OrderServices.Remove(line);
            await _db.SaveChangesAsync();
            await Recalculate(orderId);
        }

        return RedirectToAction(nameof(Edit), new { id = orderId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var order = await _db.Orders.Include(o => o.Items).Include(o => o.ServiceLines).FirstOrDefaultAsync(o => o.OrderID == id);
        if (order != null)
        {
            var hasTasks = await _db.Tasks.AnyAsync(t => t.OrderID == id);
            if (hasTasks)
            {
                TempData["Error"] = "Заказ нельзя удалить, пока по нему назначены задачи.";
                return RedirectToAction(nameof(Index));
            }

            _db.OrderItems.RemoveRange(order.Items);
            _db.OrderServices.RemoveRange(order.ServiceLines);
            _db.Orders.Remove(order);
            await _db.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }

    private async Task Recalculate(int orderId)
    {
        var order = await _db.Orders.Include(o => o.Items).Include(o => o.ServiceLines).FirstAsync(o => o.OrderID == orderId);
        order.TotalCost = OrderPricing.Calculate(order.Items, order.ServiceLines);
        await _db.SaveChangesAsync();
    }

    private async Task<CustomerOrder?> LoadOrder(int id) =>
        await _db.Orders
            .Include(o => o.Request).ThenInclude(r => r!.Client)
            .Include(o => o.Items).ThenInclude(i => i.Product)
            .Include(o => o.ServiceLines).ThenInclude(l => l.Service)
            .FirstOrDefaultAsync(o => o.OrderID == id);

    private async Task LoadLists()
    {
        ViewBag.Requests = await _db.Requests.Include(r => r.Client).OrderByDescending(r => r.RequestID).ToListAsync();
        ViewBag.Products = await _db.Products.OrderBy(p => p.ProductName).ToListAsync();
        ViewBag.Services = await _db.Services.OrderBy(s => s.ServiceName).ToListAsync();
        ViewBag.Statuses = Catalogs.OrderStatuses;
    }
}
