namespace OrderManagement;

public sealed class ReceiptPrinter
{
    private const string BannerLine = "================================";
    private const string SectionLine = "--------------------------------";

    public void PrintHeader()
    {
        Console.WriteLine(BannerLine);
        Console.WriteLine("       ORDER PROCESSING");
        Console.WriteLine(BannerLine);
    }

    public void PrintError(string message) => Console.WriteLine(message);

    public void PrintReceipt(Order order)
    {
        Console.WriteLine($"{order.PaymentMethod} payment selected.");
        PrintCustomer(order.Customer, order.PaymentMethod);
        PrintItems(order.Items);
        PrintTotals(order);
    }

    public void PrintFooter()
    {
        Console.WriteLine("Order processed successfully.");
        Console.WriteLine(BannerLine);
    }

    private static void PrintCustomer(Customer customer, PaymentMethod paymentMethod)
    {
        Console.WriteLine(SectionLine);
        Console.WriteLine($"Customer: {customer.Name}");
        Console.WriteLine($"Email: {customer.Email}");
        Console.WriteLine($"Address: {customer.Address}");
        Console.WriteLine($"Payment: {paymentMethod}");
        Console.WriteLine(SectionLine);
    }

    private static void PrintItems(IReadOnlyList<OrderItem> items)
    {
        foreach (var item in items)
        {
            Console.WriteLine($"{item.ProductName} | {item.Quantity} | {item.Price} | {item.LineTotal}");
        }
    }

    private static void PrintTotals(Order order)
    {
        Console.WriteLine(SectionLine);
        Console.WriteLine($"Subtotal: {order.Pricing.Subtotal}");
        Console.WriteLine($"Discount: {order.Pricing.Discount}");
        Console.WriteLine($"Final Amount: {order.Pricing.FinalAmount}");
        Console.WriteLine($"Order ID: {order.Id}");
    }
}
