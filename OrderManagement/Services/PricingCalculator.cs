namespace OrderManagement;

public sealed class PricingCalculator
{
    private const decimal NoDiscount = 0m;

    private static readonly Dictionary<string, decimal> DiscountRates = new()
    {
        ["SAVE10"] = 0.10m,
        ["SAVE20"] = 0.20m,
        ["WELCOME"] = 0.05m
    };

    public OrderPricing Calculate(IReadOnlyList<OrderItem> items, string discountCode)
    {
        var subtotal = items.Sum(item => item.LineTotal);
        return new OrderPricing(subtotal, CalculateDiscount(subtotal, discountCode));
    }

    private static decimal CalculateDiscount(decimal subtotal, string discountCode)
    {
        return DiscountRates.TryGetValue(discountCode ?? string.Empty, out var rate)
            ? subtotal * rate
            : NoDiscount;
    }
}
