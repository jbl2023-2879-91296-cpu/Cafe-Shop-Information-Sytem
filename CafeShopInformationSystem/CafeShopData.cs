using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace CafeShopInformationSystem;

internal sealed class CafeShopData
{
    public List<CustomerRecord> Customers { get; } = [];
    public List<ProductRecord> Products { get; } = [];
    public List<InventoryRecord> InventoryItems { get; } = [];
    public List<OrderRecord> Orders { get; } = [];

    public static CafeShopData Load()
    {
        string baseDirectory = AppContext.BaseDirectory;
        string[] candidatePaths =
        [
            Path.Combine(baseDirectory, "cafe_shop-Triggers.sql"),
            Path.GetFullPath(Path.Combine(baseDirectory, @"..\..\..\..\cafe_shop-Triggers.sql")),
            Path.Combine(Directory.GetCurrentDirectory(), "cafe_shop-Triggers.sql"),
            Path.GetFullPath(Path.Combine(Directory.GetCurrentDirectory(), @"..\cafe_shop-Triggers.sql"))
        ];

        string? filePath = candidatePaths.FirstOrDefault(File.Exists);
        CafeShopData data = new();

        if (filePath is null)
        {
            return data;
        }

        string sql = File.ReadAllText(filePath);
        data.Customers.AddRange(ParseCustomers(sql));
        data.Products.AddRange(ParseProducts(sql));
        data.InventoryItems.AddRange(ParseInventory(sql));
        data.Orders.AddRange(ParseOrders(sql));

        return data;
    }

    public int LowStockCount =>
        InventoryItems.Count(item => item.StockQty <= item.ReorderLevel);

    public decimal TotalSales =>
        Orders.Sum(order => order.OrderTotal);

    public int ActiveProductsCount =>
        Products.Count(product => product.IsActive);

    public IEnumerable<(OrderRecord Order, CustomerRecord? Customer)> GetOrderSummary()
    {
        return Orders.Select(order => (order, Customers.FirstOrDefault(customer => customer.CustomerId == order.CustomerId)));
    }

    public IEnumerable<(InventoryRecord Inventory, ProductRecord? Product)> GetInventorySummary()
    {
        return InventoryItems.Select(item => (item, Products.FirstOrDefault(product => product.ProductId == item.ProductId)));
    }

    private static IEnumerable<CustomerRecord> ParseCustomers(string sql)
    {
        foreach (List<string> values in ExtractInsertRows(sql, "customers"))
        {
            yield return new CustomerRecord(
                ParseInt(values[0]),
                values[1],
                values[2],
                values[3],
                ParseDate(values[4]));
        }
    }

    private static IEnumerable<ProductRecord> ParseProducts(string sql)
    {
        foreach (List<string> values in ExtractInsertRows(sql, "products"))
        {
            yield return new ProductRecord(
                ParseInt(values[0]),
                values[1],
                values[2],
                ParseDecimal(values[3]),
                ParseBool(values[4]),
                ParseDate(values[5]));
        }
    }

    private static IEnumerable<InventoryRecord> ParseInventory(string sql)
    {
        foreach (List<string> values in ExtractInsertRows(sql, "inventory"))
        {
            yield return new InventoryRecord(
                ParseInt(values[0]),
                ParseInt(values[1]),
                ParseInt(values[2]),
                ParseDate(values[3]));
        }
    }

    private static IEnumerable<OrderRecord> ParseOrders(string sql)
    {
        foreach (List<string> values in ExtractInsertRows(sql, "orders"))
        {
            yield return new OrderRecord(
                ParseInt(values[0]),
                ParseInt(values[1]),
                values[2],
                ParseDecimal(values[3]),
                ParseDate(values[4]));
        }
    }

    private static IEnumerable<List<string>> ExtractInsertRows(string sql, string tableName)
    {
        Match match = Regex.Match(
            sql,
            $@"INSERT INTO `{Regex.Escape(tableName)}` VALUES (?<values>.+?);",
            RegexOptions.Singleline);

        if (!match.Success)
        {
            yield break;
        }

        string valuesBlock = match.Groups["values"].Value.Trim();

        foreach (string row in SplitRows(valuesBlock))
        {
            yield return SplitFields(row);
        }
    }

    private static IEnumerable<string> SplitRows(string valuesBlock)
    {
        List<string> rows = [];
        StringBuilder current = new();
        bool inString = false;
        int depth = 0;

        foreach (char character in valuesBlock)
        {
            if (character == '\'' && (current.Length == 0 || current[^1] != '\\'))
            {
                inString = !inString;
            }

            if (!inString)
            {
                if (character == '(')
                {
                    depth++;
                }
                else if (character == ')')
                {
                    depth--;
                }
            }

            current.Append(character);

            if (depth == 0 && character == ')')
            {
                rows.Add(current.ToString());
                current.Clear();
            }
        }

        return rows.Select(row => row.Trim().TrimStart(',').Trim().Trim('(', ')'));
    }

    private static List<string> SplitFields(string row)
    {
        List<string> fields = [];
        StringBuilder current = new();
        bool inString = false;

        foreach (char character in row)
        {
            if (character == '\'' && (current.Length == 0 || current[^1] != '\\'))
            {
                inString = !inString;
            }

            if (character == ',' && !inString)
            {
                fields.Add(CleanValue(current.ToString()));
                current.Clear();
                continue;
            }

            current.Append(character);
        }

        fields.Add(CleanValue(current.ToString()));
        return fields;
    }

    private static string CleanValue(string value)
    {
        string trimmed = value.Trim();
        if (trimmed.StartsWith('\'') && trimmed.EndsWith('\''))
        {
            trimmed = trimmed[1..^1];
        }

        return trimmed.Replace("\\'", "'");
    }

    private static int ParseInt(string value) => int.Parse(value, CultureInfo.InvariantCulture);

    private static decimal ParseDecimal(string value) => decimal.Parse(value, CultureInfo.InvariantCulture);

    private static bool ParseBool(string value) => value == "1";

    private static DateTime ParseDate(string value) => DateTime.Parse(value, CultureInfo.InvariantCulture);
}

internal sealed record CustomerRecord(int CustomerId, string FullName, string Phone, string Email, DateTime CreatedAt);

internal sealed record ProductRecord(int ProductId, string ProductName, string Category, decimal Price, bool IsActive, DateTime CreatedAt);

internal sealed record InventoryRecord(int ProductId, int StockQty, int ReorderLevel, DateTime UpdatedAt);

internal sealed record OrderRecord(int OrderId, int CustomerId, string OrderStatus, decimal OrderTotal, DateTime OrderedAt);
