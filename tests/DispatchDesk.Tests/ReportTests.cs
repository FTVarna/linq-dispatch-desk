using Xunit;

namespace DispatchDesk.Tests;

public class ReportTests
{
    [Fact]
    public void QueryReadsTheSourceWhenEnumerated()
    {
        var orders = DemoOrders.Create();
        var query = PickList.ReadyRows(orders);
        DemoOrders.ApplyWarehouseUpdates(orders);

        Assert.Equal(
            new[] { new PickRow("A100", "Desk lamp", 5), new PickRow("A102", "Bookshelf", 4) },
            query);
    }

    [Fact]
    public void EnumeratingTwiceCanGiveDifferentRowsAndQuantities()
    {
        var orders = DemoOrders.Create();
        var query = PickList.ReadyRows(orders);
        var preview = query.ToArray();

        DemoOrders.ApplyWarehouseUpdates(orders);
        var export = query.ToArray();

        Assert.Equal(new[] { "A100", "A101" }, preview.Select(row => row.OrderId));
        Assert.Equal(new[] { 2, 1 }, preview.Select(row => row.Units));
        Assert.Equal(new[] { "A100", "A102" }, export.Select(row => row.OrderId));
        Assert.Equal(new[] { 5, 4 }, export.Select(row => row.Units));
    }

    [Fact]
    public void ProjectedSnapshotKeepsPreviewAndExportIdentical()
    {
        var orders = DemoOrders.Create();
        var rows = PickList.ReadyRows(orders).ToList();
        var preview = CsvReport.Format(rows);

        DemoOrders.ApplyWarehouseUpdates(orders);
        orders[0].Product = "Floor lamp";
        orders.Clear();

        Assert.Equal(preview, CsvReport.Format(rows));
        Assert.Equal(new PickRow("A100", "Desk lamp", 2), rows[0]);
        Assert.Equal(2, rows.Count);
    }

    [Fact]
    public void ListOfOrdersKeepsReferencesToMutableObjects()
    {
        var orders = DemoOrders.Create();
        var copiedList = orders.Where(order => order.Status == OrderStatus.Ready).ToList();

        DemoOrders.ApplyWarehouseUpdates(orders);

        Assert.Equal(new[] { "A100", "A101" }, copiedList.Select(order => order.Id));
        Assert.Equal(5, copiedList[0].Units);
        Assert.Equal(OrderStatus.Dispatched, copiedList[1].Status);
        Assert.Same(orders[0], copiedList[0]);
    }

    [Fact]
    public void EmptyReportHasOnlyAHeader() =>
        Assert.Equal("OrderId,Product,Units\r\n", CsvReport.Format(PickList.ReadyRows([])));

    [Fact]
    public void CsvPreservesCommasQuotesAndNewlines()
    {
        var row = new PickRow("A,1", "Desk \"lamp\"\nlarge", 2);
        Assert.Equal(
            "OrderId,Product,Units\r\n\"A,1\",\"Desk \"\"lamp\"\"\nlarge\",2\r\n",
            CsvReport.Format([row]));
    }
}
