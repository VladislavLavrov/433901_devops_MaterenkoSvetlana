using CrmMetal.Models;
using CrmMetal.Services;

namespace CrmMetal.Tests;

public class OrderPricingTests
{
    [Fact]
    public void Empty_order_costs_zero()
    {
        var total = OrderPricing.Calculate([], []);
        Assert.Equal(0m, total);
    }

    [Fact]
    public void Total_is_sum_of_product_lines_and_services()
    {
        var items = new[]
        {
            new OrderItem { Quantity = 2.5m, Price = 68500m },
            new OrderItem { Quantity = 10m, Price = 120m }
        };
        var services = new[]
        {
            new OrderServiceLine { Quantity = 4, Price = 1500m }
        };

        var total = OrderPricing.Calculate(items, services);

        Assert.Equal(178450m, total);
    }

    [Fact]
    public void Total_is_rounded_to_kopecks()
    {
        var items = new[] { new OrderItem { Quantity = 0.333m, Price = 10m } };
        var total = OrderPricing.Calculate(items, []);
        Assert.Equal(3.33m, total);
    }
}
