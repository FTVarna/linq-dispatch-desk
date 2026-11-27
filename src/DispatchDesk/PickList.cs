namespace DispatchDesk;

public static class PickList
{
    public static IEnumerable<PickRow> ReadyRows(IEnumerable<Order> orders) =>
        orders
            .Where(order => order.Status == OrderStatus.Ready)
            .Select(order => new PickRow(order.Id, order.Product, order.Units));
}
