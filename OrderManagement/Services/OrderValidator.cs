namespace OrderManagement;

public sealed class OrderValidator
{
    public void Validate(OrderRequest request)
    {
        EnsureHasItems(request.Items);
        EnsureCustomerIsComplete(request.Customer);
        EnsurePaymentMethodIsSupported(request.PaymentMethod);
        EnsureItemsCanBeOrdered(request.Items);
    }

    private static void EnsureHasItems(IReadOnlyList<OrderItem> items)
    {
        Ensure(items is { Count: > 0 }, "Order items cannot be empty.");
    }

    private static void EnsureCustomerIsComplete(Customer customer)
    {
        Ensure(!string.IsNullOrEmpty(customer.Name), "Customer name is required.");
        Ensure(!string.IsNullOrEmpty(customer.Email), "Email is required.");
        Ensure(!string.IsNullOrEmpty(customer.Address), "Address is required.");
    }

    private static void EnsurePaymentMethodIsSupported(string paymentMethod)
    {
        Ensure(Enum.GetNames<PaymentMethod>().Contains(paymentMethod), "Invalid payment method.");
    }

    private static void EnsureItemsCanBeOrdered(IReadOnlyList<OrderItem> items)
    {
        foreach (var item in items)
        {
            Ensure(item.HasValidDetails, "Invalid product details.");
            Ensure(item.HasSufficientStock, $"Insufficient stock for {item.ProductName}");
        }
    }

    private static void Ensure(bool condition, string errorMessage)
    {
        if (!condition)
        {
            throw new OrderValidationException(errorMessage);
        }
    }
}
