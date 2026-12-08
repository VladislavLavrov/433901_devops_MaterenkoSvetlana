using CrmMetal.Models;

namespace CrmMetal.Services;

public static class OrderPricing
{
    public static decimal Calculate(IEnumerable<OrderItem> items, IEnumerable<OrderServiceLine> services)
    {
        decimal sum = 0;
        foreach (var item in items)
            sum += item.Quantity * item.Price;
        foreach (var line in services)
            sum += line.Quantity * line.Price;
        return decimal.Round(sum, 2, MidpointRounding.AwayFromZero);
    }
}
