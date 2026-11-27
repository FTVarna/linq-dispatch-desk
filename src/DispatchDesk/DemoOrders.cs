namespace DispatchDesk;

public static class DemoOrders
{
    public static List<Order> Create() =>
    [
        new("A100", "Desk lamp", 2, OrderStatus.Ready),
        new("A101", "Chair", 1, OrderStatus.Ready),
        new("A102", "Bookshelf", 4, OrderStatus.Waiting)
    ];

    public static void ApplyWarehouseUpdates(List<Order> orders)
    {
        orders.Single(order => order.Id == "A100").Units = 5;
        orders.Single(order => order.Id == "A101").Status = OrderStatus.Dispatched;
        orders.Single(order => order.Id == "A102").Status = OrderStatus.Ready;
    }
}
