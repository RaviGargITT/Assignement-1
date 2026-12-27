namespace OrderManagement;

public sealed class OrderHistory(string filePath)
{
    private readonly List<Order> _orders = [];

    public void Add(Order order)
    {
        _orders.Add(order);
        File.AppendAllText(filePath, ToCsvLine(order) + Environment.NewLine);
    }

    public void Print()
    {
        Console.WriteLine("ORDER HISTORY");
        foreach (var order in _orders)
        {
            Console.WriteLine($"{order.Id} - {order.Customer.Name} - {order.Pricing.FinalAmount}");
        }
    }

    private static string ToCsvLine(Order order) =>
        $"{order.Id},{order.Customer.Name},{order.Customer.Email},{order.Pricing.FinalAmount}";
}
