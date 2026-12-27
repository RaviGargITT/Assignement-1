namespace OrderManagement;

public sealed class OrderItem
{
    public required string ProductName { get; init; }
    public required decimal Price { get; init; }
    public required int Quantity { get; init; }
    public required int AvailableStock { get; set; }

    public decimal LineTotal => Price * Quantity;
    public bool HasValidDetails => Quantity > 0 && Price > 0;
    public bool HasSufficientStock => Quantity <= AvailableStock;

    public void RemoveOrderedQuantityFromStock() => AvailableStock -= Quantity;
}
