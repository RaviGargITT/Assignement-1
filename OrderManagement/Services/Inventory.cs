namespace OrderManagement;

public interface IInventory
{
    void RemoveStock(IReadOnlyList<OrderItem> items);
}

public sealed class Inventory : IInventory
{
    public void RemoveStock(IReadOnlyList<OrderItem> items)
    {
        foreach (var item in items)
        {
            item.RemoveOrderedQuantityFromStock();
        }
    }
}

public sealed class UntrackedInventory : IInventory
{
    public void RemoveStock(IReadOnlyList<OrderItem> items) { }
}
