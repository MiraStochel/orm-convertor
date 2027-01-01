FILE: Customer.cs | CSharpEntity
```csharp
namespace Shop;

public class Customer
{
    public int CustomerId { get; set; }

    public string Name { get; set; } = null!;

    public string? City { get; set; }

    public string Label => Name + " (" + City + ")";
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
using System.Data;
using Dapper;

namespace Shop;

public static class FindOrderBuyersQuery
{
    public static List<dynamic> FindOrderBuyers(IDbConnection connection)
    {
        const string sql = """
            SELECT o.OrderId, b.Name AS BuyerName
            FROM [{{schema}}].[Orders] AS o
            LEFT JOIN [{{schema}}].[Customers] AS b ON b.CustomerId = o.BuyerCustomerId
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
            SELECT o.OrderId, o.Total
            FROM [{{schema}}].[Orders] AS o
            INNER JOIN [{{schema}}].[Customers] AS p ON p.CustomerId = o.PayerCustomerId
            WHERE p.Name = @name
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
            SELECT o.OrderId, o.ShipTo_Street AS Street
            FROM [{{schema}}].[Orders] AS o
            WHERE (@city IS NULL AND o.ShipTo_City IS NULL) OR o.ShipTo_City = @city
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
            SELECT c.CustomerId, c.Name + N' (' + ISNULL(c.City, N'') + N')' AS Label
            FROM [{{schema}}].[Customers] AS c
            """;

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact model version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Customer.Label is not mapped by EF Core (getter-only), so FindCustomerLabels computes it client-side in C#, where a null City is treated as an empty string. The SQL reproduces this with ISNULL(c.City, N''), giving 'Name ()' for a null City instead of NULL.",
    "Order.ShipTo is an owned type stored in the Orders table as ShipTo_Street and ShipTo_City. Dapper cannot map owned types, so Order is flat with those columns as properties. Address is translated as a plain class with Street and City and is not used by any query.",
    "Owned-type and EF attributes (Owned, Precision, MaxLength) are dropped from the entity classes because Dapper does not use them. The precision DECIMAL(10,2) and the column lengths remain defined by the existing tables.",
    "ShopContext.cs has no Dapper counterpart: there is no context, no DbSet and no model configuration. The schema is written into each SQL text as [{{schema}}] and no file is produced for it, since the input forbids repository and configuration classes.",
    "The query class names carry a Query suffix (for example FindOrderBuyersQuery) because a C# member cannot have the same name as its enclosing type. The public static method names match the query file names as required.",
    "FindOrderBuyers uses a LEFT JOIN because BuyerCustomerId is nullable, so BuyerName is NULL for orders without a buyer. FindOrdersPaidBy uses an INNER JOIN because PayerCustomerId is a required foreign key.",
    "FindOrdersPaidBy compares with p.Name = @name. Name is NOT NULL, so a null parameter yields no rows in both EF and SQL. Comparison uses the database collation SQL_Latin1_General_CP1_CI_AS, as EF does.",
    "FindOrdersShippedTo uses a null-aware comparison, (@city IS NULL AND o.ShipTo_City IS NULL) OR o.ShipTo_City = @city, to mirror EF's null handling when the city parameter is null. For a non-null city it is equivalent to a plain equality.",
    "The queries have no ORDER BY, as the source LINQ has none, so row order is unspecified. Comparisons of rows are therefore assumed to be order-insensitive or to rely on the same server plan.",
    "Projections are returned as List<dynamic>. Dapper maps NULL database values to null in dynamic rows, and decimal columns come back as decimal.",
    "No command timeout is set in the code, so the caller's configured 120-second timeout applies. Default Dapper settings are used throughout, with no type handlers or type maps."
  ]
}
```