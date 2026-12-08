using CrmMetal.Models;
using Microsoft.EntityFrameworkCore;

namespace CrmMetal.Data;

public class CrmDbContext : DbContext
{
    public CrmDbContext(DbContextOptions<CrmDbContext> options) : base(options) { }

    public DbSet<Employee> Users => Set<Employee>();
    public DbSet<Client> Clients => Set<Client>();
    public DbSet<Request> Requests => Set<Request>();
    public DbSet<CustomerOrder> Orders => Set<CustomerOrder>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<ServiceItem> Services => Set<ServiceItem>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();
    public DbSet<OrderServiceLine> OrderServices => Set<OrderServiceLine>();
    public DbSet<TaskStatusRecord> TaskStatuses => Set<TaskStatusRecord>();
    public DbSet<WorkTask> Tasks => Set<WorkTask>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Request>()
            .HasOne(r => r.Client)
            .WithMany(c => c.Requests)
            .HasForeignKey(r => r.ClientID)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Request>()
            .HasOne(r => r.User)
            .WithMany(u => u.Requests)
            .HasForeignKey(r => r.UserID)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<CustomerOrder>()
            .HasOne(o => o.Request)
            .WithMany(r => r.Orders)
            .HasForeignKey(o => o.RequestID)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<OrderItem>()
            .HasOne(i => i.Order)
            .WithMany(o => o.Items)
            .HasForeignKey(i => i.OrderID)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<OrderItem>()
            .HasOne(i => i.Product)
            .WithMany(p => p.OrderItems)
            .HasForeignKey(i => i.ProductID)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<OrderServiceLine>()
            .HasOne(l => l.Order)
            .WithMany(o => o.ServiceLines)
            .HasForeignKey(l => l.OrderID)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<OrderServiceLine>()
            .HasOne(l => l.Service)
            .WithMany(s => s.OrderServices)
            .HasForeignKey(l => l.ServiceID)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<WorkTask>()
            .HasOne(t => t.User)
            .WithMany(u => u.Tasks)
            .HasForeignKey(t => t.UserID)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<WorkTask>()
            .HasOne(t => t.Order)
            .WithMany(o => o.Tasks)
            .HasForeignKey(t => t.OrderID)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<WorkTask>()
            .HasOne(t => t.Status)
            .WithMany(s => s.Tasks)
            .HasForeignKey(t => t.StatusID)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
