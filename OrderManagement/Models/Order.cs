namespace OrderManagement;

public sealed record Order(
    Guid Id,
    Customer Customer,
    IReadOnlyList<OrderItem> Items,
    PaymentMethod PaymentMethod,
    OrderPricing Pricing);
