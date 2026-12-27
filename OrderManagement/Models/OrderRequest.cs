namespace OrderManagement;

public sealed record OrderRequest(
    IReadOnlyList<OrderItem> Items,
    Customer Customer,
    string PaymentMethod,
    string DiscountCode);
