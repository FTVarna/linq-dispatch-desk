using System.Text;
using DispatchDesk;

var mode = args.Length == 0 ? "both" : args[0].ToLowerInvariant();
if (args.Length > 2 || mode is not ("deferred" or "snapshot" or "both"))
{
    Console.Error.WriteLine("Usage: DispatchDesk [deferred|snapshot|both] [output-directory]");
    return 2;
}

var directory = args.Length == 2 ? args[1] : "exports";
try
{
    Directory.CreateDirectory(directory);
    var modes = mode == "both" ? new[] { "deferred", "snapshot" } : new[] { mode };
    foreach (var scenario in modes)
        RunDemo(scenario, directory);
    return 0;
}
catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException)
{
    Console.Error.WriteLine(ex.Message);
    return 1;
}

static void RunDemo(string mode, string directory)
{
    var orders = DemoOrders.Create();
    var rows = PickList.ReadyRows(orders);
    if (mode == "snapshot")
        rows = rows.ToList();

    Console.WriteLine($"[{mode}] Preview");
    foreach (var row in rows)
        Console.WriteLine($"{row.OrderId} | {row.Product} | {row.Units}");

    // The first enumeration has finished before these updates occur.
    DemoOrders.ApplyWarehouseUpdates(orders);

    var csv = CsvReport.Format(rows);
    var path = Path.Combine(directory, $"{mode}-pick-list.csv");
    File.WriteAllText(path, csv, new UTF8Encoding(false));
    Console.WriteLine($"[{mode}] Export");
    Console.Write(csv);
    Console.WriteLine($"Saved {Path.GetFullPath(path)}");
    Console.WriteLine();
}
