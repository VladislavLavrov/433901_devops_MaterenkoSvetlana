using CrmMetal.Models;
using CrmMetal.Services;
using Microsoft.EntityFrameworkCore;

namespace CrmMetal.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(CrmDbContext db)
    {
        if (await db.Users.AnyAsync())
            return;

        var statuses = new[]
        {
            new TaskStatusRecord { StatusName = "Новая" },
            new TaskStatusRecord { StatusName = "В работе" },
            new TaskStatusRecord { StatusName = "Выполнена" }
        };
        db.TaskStatuses.AddRange(statuses);

        var admin = new Employee
        {
            FullName = "Смирнова Анна Сергеевна",
            Login = "admin",
            Password = PasswordHasher.Hash("admin123"),
            Position = "Администратор",
            Role = "Администратор"
        };
        var manager = new Employee
        {
            FullName = "Иванов Петр Алексеевич",
            Login = "ivanov",
            Password = PasswordHasher.Hash("ivanov123"),
            Position = "Менеджер по продажам",
            Role = "Менеджер"
        };
        db.Users.AddRange(admin, manager);

        var sheet = new Product
        {
            ProductName = "Лист горячекатаный",
            Category = "Листовой прокат",
            SteelGrade = "Ст3сп",
            Size = "4x1500x6000",
            Unit = "т"
        };
        var pipe = new Product
        {
            ProductName = "Труба электросварная",
            Category = "Трубный прокат",
            SteelGrade = "09Г2С",
            Size = "108x4",
            Unit = "м"
        };
        var rebar = new Product
        {
            ProductName = "Арматура",
            Category = "Сортовой прокат",
            SteelGrade = "А500С",
            Size = "12",
            Unit = "т"
        };
        db.Products.AddRange(sheet, pipe, rebar);

        var cutting = new ServiceItem { ServiceName = "Резка в размер", Price = 1500m };
        var bending = new ServiceItem { ServiceName = "Гибка", Price = 2000m };
        var delivery = new ServiceItem { ServiceName = "Доставка по городу", Price = 3500m };
        db.Services.AddRange(cutting, bending, delivery);

        var client = new Client
        {
            CompanyName = "ООО «УралСтальСнаб»",
            INN = "6670123456",
            ContactPerson = "Петров Алексей Сергеевич",
            Phone = "+7 (343) 200-10-20",
            Email = "petrov@uralstal.example",
            Address = "Екатеринбург, ул. Промышленная, 15",
            Comment = "Демонстрационная запись, не из материалов ВКР"
        };
        db.Clients.Add(client);
        await db.SaveChangesAsync();

        var request = new Request
        {
            ClientID = client.ClientID,
            UserID = manager.UserID,
            RequestDate = DateTime.Today,
            Description = "Лист Ст3сп и резка в размер для партии ограждений",
            Status = Catalogs.RequestStatuses[0]
        };
        db.Requests.Add(request);
        await db.SaveChangesAsync();

        var order = new CustomerOrder
        {
            RequestID = request.RequestID,
            OrderNumber = "ЗК-0001",
            OrderDate = DateTime.Today,
            PlannedDate = DateTime.Today.AddDays(7),
            Status = Catalogs.OrderStatuses[0],
            TotalCost = 0
        };
        db.Orders.Add(order);
        await db.SaveChangesAsync();

        var item = new OrderItem { OrderID = order.OrderID, ProductID = sheet.ProductID, Quantity = 2.5m, Price = 68500m };
        var line = new OrderServiceLine { OrderID = order.OrderID, ServiceID = cutting.ServiceID, Quantity = 4, Price = cutting.Price };
        db.OrderItems.Add(item);
        db.OrderServices.Add(line);
        order.TotalCost = OrderPricing.Calculate([item], [line]);

        db.Tasks.Add(new WorkTask
        {
            UserID = manager.UserID,
            OrderID = order.OrderID,
            TaskName = "Согласовать дату отгрузки",
            Deadline = DateTime.Today.AddDays(2),
            StatusID = statuses[0].StatusID
        });
        await db.SaveChangesAsync();
    }
}
