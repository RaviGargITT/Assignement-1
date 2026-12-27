namespace OrderManagement;

public interface IOrderNotifier
{
    void SendConfirmation(Customer customer);
}

public sealed class EmailNotifier : IOrderNotifier
{
    public void SendConfirmation(Customer customer)
    {
        // Sending is only simulated; no real email leaves the application.
        Console.WriteLine($"Sending confirmation email to {customer.Email}");
        Console.WriteLine("Email sent successfully.");
    }
}

public sealed class SilentNotifier : IOrderNotifier
{
    public void SendConfirmation(Customer customer) { }
}
