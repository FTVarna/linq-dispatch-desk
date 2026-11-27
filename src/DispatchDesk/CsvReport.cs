using System.Globalization;
using System.Text;

namespace DispatchDesk;

public static class CsvReport
{
    public static string Format(IEnumerable<PickRow> rows)
    {
        var csv = new StringBuilder("OrderId,Product,Units\r\n");
        foreach (var row in rows)
        {
            csv.Append(Quote(row.OrderId)).Append(',')
                .Append(Quote(row.Product)).Append(',')
                .Append(row.Units.ToString(CultureInfo.InvariantCulture)).Append("\r\n");
        }
        return csv.ToString();
    }

    private static string Quote(string value) => "\"" + value.Replace("\"", "\"\"") + "\"";
}
