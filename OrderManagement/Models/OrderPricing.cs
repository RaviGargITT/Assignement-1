namespace OrderManagement;

public sealed record OrderPricing(decimal Subtotal, decimal Discount)
{
    public decimal FinalAmount => Subtotal - Discount;
}
