namespace DispatchDesk;

public enum OrderStatus { Waiting, Ready, Dispatched }

public sealed class Order(string id, string product, int units, OrderStatus status)
{
    public string Id { get; } = id;
    public string Product { get; set; } = product;
    public int Units { get; set; } = units;
    public OrderStatus Status { get; set; } = status;
}

public sealed record PickRow(string OrderId, string Product, int Units);
