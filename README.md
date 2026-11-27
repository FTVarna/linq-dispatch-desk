# LINQ Dispatch Desk

The companion C# project for the Medium article **LINQ Hasn’t Done the Work Yet**. A warehouse preview and CSV export read the same report twice, with order updates between the reads.

Article link: https://medium.com/@fvarna/linq-hasnt-done-the-work-yet-afd9739103fc

The `deferred` scenario demonstrates how a LINQ query can return different rows on its next enumeration. The `snapshot` scenario materialises projected report values before the preview so both outputs agree.

## Run

Install the .NET 10 SDK and run these commands from this folder.

```sh
dotnet restore DispatchDesk.slnx --configfile NuGet.Config
dotnet run --project src/DispatchDesk
```

The app uses only the .NET base libraries. The solution's test project uses xUnit, which needs NuGet access on first restore.

The default run executes both scenarios and creates two CSV files in `exports`, relative to the current working directory. Repeated runs replace those demo files.

| Scenario | Preview | Export |
| --- | --- | --- |
| Deferred | A100, Desk lamp, 2; A101, Chair, 1 | A100, Desk lamp, 5; A102, Bookshelf, 4 |
| Snapshot | A100, Desk lamp, 2; A101, Chair, 1 | A100, Desk lamp, 2; A101, Chair, 1 |

To run just one scenario or choose an output directory, pass arguments after `--`.

```sh
dotnet run --project src/DispatchDesk -- deferred
dotnet run --project src/DispatchDesk -- snapshot
dotnet run --project src/DispatchDesk -- both ./my-exports
```

Exit codes are 0 on success, 1 on an output error and 2 for invalid arguments. Each scenario begins with its own fresh sample orders. Updates happen sequentially, after the preview and before the export.

## Read the code

- [PickList.cs](src/DispatchDesk/PickList.cs) defines the deferred filter and projection.
- [Order.cs](src/DispatchDesk/Order.cs) contains the mutable source orders and value-based report rows.
- [DemoOrders.cs](src/DispatchDesk/DemoOrders.cs) defines the three orders and the updates between reads.
- [Program.cs](src/DispatchDesk/Program.cs) runs both scenarios. The snapshot branch calls `ToList()` before displaying the preview.
- [CsvReport.cs](src/DispatchDesk/CsvReport.cs) enumerates the rows and formats the export.
- [ReportTests.cs](tests/DispatchDesk.Tests/ReportTests.cs) checks deferred reads, changed results, snapshot stability, shallow list copies and CSV formatting.

## Test

```sh
dotnet test DispatchDesk.slnx
```

Try moving the snapshot's `ToList()` call below the warehouse update. The report will then capture the updated state. The snapshot test specifies the intended boundary by capturing values before any update.