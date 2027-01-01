FILE: Customer.cs | CSharpEntity
```csharp
namespace Shop;

public class Customer
{
    public int CustomerId { get; set; }

    public string Name { get; set; } = null!;

    public string? City { get; set; }
}
```
FILE: Order.cs | CSharpEntity
```csharp
namespace Shop;

public class Order
{
    public int OrderId { get; set; }

    public decimal Total { get; set; }

    public int? BuyerCustomerId { get; set; }

    public int PayerCustomerId { get; set; }

    public string? ShipTo_Street { get; set; }

    public string? ShipTo_City { get; set; }
}
```
FILE: FindOrderBuyers.query.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindOrderBuyersQuery
{
    public static List<dynamic> FindOrderBuyers(IDbConnection connection)
    {
        const string sql = """
            SELECT o.OrderId, c.Name AS BuyerName
            FROM [{{schema}}].[Orders] AS o
            LEFT JOIN [{{schema}}].[Customers] AS c ON c.CustomerId = o.BuyerCustomerId
            ORDER BY o.OrderId
            """;
        return connection.Query<dynamic>(sql).ToList();
    }
}
```
FILE: FindOrdersPaidBy.query.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindOrdersPaidByQuery
{
    public static List<dynamic> FindOrdersPaidBy(IDbConnection connection, string name)
    {
        const string sql = """
            SELECT o.OrderId, o.Total
            FROM [{{schema}}].[Orders] AS o
            INNER JOIN [{{schema}}].[Customers] AS p ON p.CustomerId = o.PayerCustomerId
            WHERE p.Name = @name
            ORDER BY o.OrderId
            """;
        return connection.Query<dynamic>(sql, new { name }).ToList();
    }
}
```
FILE: FindOrdersShippedTo.query.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindOrdersShippedToQuery
{
    public static List<dynamic> FindOrdersShippedTo(IDbConnection connection, string city)
    {
        const string sql = """
            SELECT o.OrderId, o.ShipTo_Street AS Street
            FROM [{{schema}}].[Orders] AS o
            WHERE o.ShipTo_City = @city
            ORDER BY o.OrderId
            """;
        return connection.Query<dynamic>(sql, new { city }).ToList();
    }
}
```
FILE: FindCustomerLabels.query.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindCustomerLabelsQuery
{
    public static List<dynamic> FindCustomerLabels(IDbConnection connection)
    {
        const string sql = """
            SELECT c.CustomerId, CONCAT(c.Name, N' (', c.City, N')') AS Label
            FROM [{{schema}}].[Customers] AS c
            ORDER BY c.CustomerId
            """;
        return connection.Query<dynamic>(sql).ToList();
    }
}
```
REPORT:
```json
{
  "model": "Claude (Anthropic), exact version not stated by my interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Customer entity carries only the columns CustomerId, Name, City; the computed Label is not a column and is computed in SQL by CONCAT(Name, ' (', City, ')'), which equals the C# concatenation with a null City read as an empty string.",
    "Order entity is flat: the owned Address is stored in the columns ShipTo_Street and ShipTo_City, so they are plain properties; no Address class is written because no query reads it.",
    "FindOrderBuyers uses LEFT JOIN because Buyer is optional (BuyerCustomerId is nullable); FindOrdersPaidBy uses INNER JOIN because Payer is required.",
    "Equality uses plain = as EF Core does by default with C# null semantics off; a null parameter matches no row. Name and City comparisons use the database collation SQL_Latin1_General_CP1_CI_AS as EF does.",
    "ORDER BY on OrderId or CustomerId is added to make row order deterministic; the source query states no order.",
    "Each static class is named with a Query suffix (for example FindOrderBuyersQuery) because a member cannot share the name of its enclosing type; the method name is the query name as required.",
    "Query results are returned as List<dynamic> rows (Dapper DapperRow), since every query returns a projection.",
    "Table names use the placeholder schema {{schema}} in square brackets in every SQL text."
  ]
}
```