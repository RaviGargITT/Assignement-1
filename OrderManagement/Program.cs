namespace OrderManagement;

internal static class Program
{
    private static void Main()
    {
        var processor = CreateOrderProcessor();

        var total = processor.ProcessOrder(CreateSampleRequest());

        Console.WriteLine($"Returned Total: {total}");
        processor.ShowOrderHistory();
        Console.ReadLine();
    }

    private static OrderProcessor CreateOrderProcessor() =>
        new(
            new OrderValidator(),
            new PricingCalculator(),
            new ReceiptPrinter(),
            new OrderHistory("order-history.txt"),
            new Inventory(),
            new EmailNotifier());

    private static OrderRequest CreateSampleRequest() =>
        new(
            Items:
            [
                new() { ProductName = "Laptop", Price = 50000m, Quantity = 1, AvailableStock = 5 },
                new() { ProductName = "Mouse", Price = 1000m, Quantity = 2, AvailableStock = 10 }
            ],
            Customer: new Customer("Rahul", "rahul@example.com", "Patna, Bihar"),
            PaymentMethod: "UPI",
            DiscountCode: "SAVE10");
}
