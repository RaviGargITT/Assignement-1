namespace OrderManagement;

public sealed class OrderProcessor(
    OrderValidator validator,
    PricingCalculator pricingCalculator,
    ReceiptPrinter receiptPrinter,
    OrderHistory history,
    IInventory inventory,
    IOrderNotifier notifier)
{
    private const decimal RejectedOrderTotal = 0m;

    public decimal ProcessOrder(OrderRequest request)
    {
        receiptPrinter.PrintHeader();
        try
        {
            validator.Validate(request);
        }
        catch (OrderValidationException exception)
        {
            receiptPrinter.PrintError(exception.Message);
            return RejectedOrderTotal;
        }

        var order = CreateOrder(request);
        CompleteOrder(order);
        return order.Pricing.FinalAmount;
    }

    public void ShowOrderHistory() => history.Print();

    private Order CreateOrder(OrderRequest request)
    {
        return new Order(
            Guid.NewGuid(),
            request.Customer,
            request.Items,
            Enum.Parse<PaymentMethod>(request.PaymentMethod),
            pricingCalculator.Calculate(request.Items, request.DiscountCode));
    }

    private void CompleteOrder(Order order)
    {
        receiptPrinter.PrintReceipt(order);
        inventory.RemoveStock(order.Items);
        history.Add(order);
        notifier.SendConfirmation(order.Customer);
        receiptPrinter.PrintFooter();
    }
}
