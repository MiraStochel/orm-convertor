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

FILE: Address.cs | CSharpEntity
```csharp
namespace Shop;

public class Address
{
    public string? Street { get; set; }

    public string? City { get; set; }
}
```

FILE: FindOrderBuyers.query.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindOrderBuyersQuery
{
    public static List<dynamic> FindOrderBuyers(IDbConnection connection)
    {
        const string sql = """
            SELECT o.[OrderId] AS [OrderId], b.[Name] AS [BuyerName]
            FROM [{{schema}}].[Orders] AS o
            LEFT JOIN [{{schema}}].[Customers] AS b ON b.[CustomerId] = o.[BuyerCustomerId]
            ORDER BY o.[OrderId]
            """;

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

FILE: FindOrdersPaidBy.query.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindOrdersPaidByQuery
{
    public static List<dynamic> FindOrdersPaidBy(IDbConnection connection, string name)
    {
        const string sql = """
            SELECT o.[OrderId] AS [OrderId], o.[Total] AS [Total]
            FROM [{{schema}}].[Orders] AS o
            INNER JOIN [{{schema}}].[Customers] AS p ON p.[CustomerId] = o.[PayerCustomerId]
            WHERE p.[Name] = @name
            ORDER BY o.[OrderId]
            """;

        return connection.Query<dynamic>(sql, new { name }).ToList();
    }
}
```

FILE: FindOrdersShippedTo.query.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindOrdersShippedToQuery
{
    public static List<dynamic> FindOrdersShippedTo(IDbConnection connection, string city)
    {
        const string sql = """
            SELECT o.[OrderId] AS [OrderId], o.[ShipTo_Street] AS [Street]
            FROM [{{schema}}].[Orders] AS o
            WHERE o.[ShipTo_City] = @city OR (o.[ShipTo_City] IS NULL AND @city IS NULL)
            ORDER BY o.[OrderId]
            """;

        return connection.Query<dynamic>(sql, new { city }).ToList();
    }
}
```

FILE: FindCustomerLabels.query.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindCustomerLabelsQuery
{
    public static List<dynamic> FindCustomerLabels(IDbConnection connection)
    {
        const string sql = """
            SELECT c.[CustomerId] AS [CustomerId],
                   c.[Name] + N' (' + ISNULL(c.[City], N'') + N')' AS [Label]
            FROM [{{schema}}].[Customers] AS c
            ORDER BY c.[CustomerId]
            """;

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, Anthropic (exact version not reported by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "ShopContext.cs has no Dapper counterpart and no file is emitted for it: its DbSets and HasDefaultSchema are replaced by the entity classes and by the schema-qualified SQL texts; the roles allow no configuration or repository file.",
    "Shop.cs is split into three entity files (Customer.cs, Order.cs, Address.cs), each holding one class of the input.",
    "Customer keeps only the mapped columns CustomerId, Name and City; the computed Label property is not a column and is not on the entity.",
    "Order is flattened to the columns of the Orders table: the owned type ShipTo becomes the columns ShipTo_Street and ShipTo_City, as EF maps them by default. Buyer and Payer are navigations and are not mapped on the entity, because Dapper does not load navigations.",
    "Address.cs is kept as a plain class matching the owned type; no query uses it.",
    "Attributes (MaxLength, Precision, Owned) are dropped: Dapper does not read them, and the column types come from the table.",
    "Each query class is named <QueryName>Query, because a public static class cannot have the same name as its method.",
    "All queries return List<dynamic> rows, because every query returns a projection.",
    "FindOrderBuyers: the optional Buyer reference becomes a LEFT JOIN on BuyerCustomerId, so BuyerName is NULL for an order without buyer.",
    "FindOrdersPaidBy: the required Payer reference becomes an INNER JOIN on PayerCustomerId; the comparison p.Name = @name uses the collation of the database, as EF's == does.",
    "FindOrdersShippedTo: the comparison is null-safe (column = @city OR both NULL), to match the null semantics EF Core applies to a nullable column compared with a possibly null value. The projected member Street is the alias of ShipTo_Street.",
    "FindCustomerLabels: Label is computed in SQL as Name + ' (' + City + ')', where a NULL City contributes empty text (ISNULL), which matches C# string concatenation of a null City in the client-side evaluation of Label.",
    "Every query has an ORDER BY on its key (OrderId or CustomerId). The source has no ordering; the key order is added only to make the row order deterministic and does not change the row set.",
    "Queries take the connection as IDbConnection and use the command timeout, transactions and session settings the caller supplies; no timeout, transaction or connection setting is added in the code.",
    "Parameter names and the free variables (name, city) are kept as in the source; the parameters are typed string."
  ]
}
```