FILE: Customer.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("Customers", Schema = "{{schema}}")]
public class Customer
{
    public int CustomerId { get; set; }

    public string Name { get; set; } = null!;

    public string? City { get; set; }
}
```

FILE: Order.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("Orders", Schema = "{{schema}}")]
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
using Dapper;
using System.Data;

namespace Shop;

public static class FindOrderBuyersQuery
{
    private const string Sql = """
        SELECT o.OrderId, b.Name AS BuyerName
        FROM [{{schema}}].[Orders] AS o
        LEFT JOIN [{{schema}}].[Customers] AS b ON b.CustomerId = o.BuyerCustomerId
        ORDER BY o.OrderId
        """;

    public static List<dynamic> FindOrderBuyers(IDbConnection connection)
        => connection.Query<dynamic>(Sql).ToList();
}
```

FILE: FindOrdersPaidBy.query.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindOrdersPaidByQuery
{
    private const string Sql = """
        SELECT o.OrderId, o.Total
        FROM [{{schema}}].[Orders] AS o
        INNER JOIN [{{schema}}].[Customers] AS p ON p.CustomerId = o.PayerCustomerId
        WHERE p.Name = @name
        ORDER BY o.OrderId
        """;

    public static List<dynamic> FindOrdersPaidBy(IDbConnection connection, string name)
        => connection.Query<dynamic>(Sql, new { name }).ToList();
}
```

FILE: FindOrdersShippedTo.query.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindOrdersShippedToQuery
{
    private const string Sql = """
        SELECT o.OrderId, o.ShipTo_Street AS Street
        FROM [{{schema}}].[Orders] AS o
        WHERE (o.ShipTo_City = @city OR (o.ShipTo_City IS NULL AND @city IS NULL))
        ORDER BY o.OrderId
        """;

    public static List<dynamic> FindOrdersShippedTo(IDbConnection connection, string city)
        => connection.Query<dynamic>(Sql, new { city }).ToList();
}
```

FILE: FindCustomerLabels.query.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindCustomerLabelsQuery
{
    private const string Sql = """
        SELECT c.CustomerId,
               c.Name + N' (' + COALESCE(c.City, N'') + N')' AS Label
        FROM [{{schema}}].[Customers] AS c
        ORDER BY c.CustomerId
        """;

    public static List<dynamic> FindCustomerLabels(IDbConnection connection)
        => connection.Query<dynamic>(Sql).ToList();
}
```

REPORT:
```json
{
  "model": "Claude, an Anthropic model (exact version not stated by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Query classes are named FindOrderBuyersQuery, FindOrdersPaidByQuery, FindOrdersShippedToQuery and FindCustomerLabelsQuery, because a class cannot share the name of its method; each holds one public static method named after its file.",
    "Projections are returned as List<dynamic>; column aliases equal the member names of the source projections (OrderId, BuyerName, Total, Street, Label).",
    "Customer entity maps CustomerId, Name and City only; the computed Label property is not a column and is not in the entity.",
    "Order entity is flat: the owned type Address is stored in the columns ShipTo_Street and ShipTo_City, which Dapper maps by name. The Address class is kept as a plain class (no table, no EF attributes) and is not used by the queries.",
    "Table attributes carry Schema = \"{{schema}}\" for documentation only; Dapper does not read them.",
    "ShopContext.cs is EF configuration only and has no translation, since no configuration is to be produced.",
    "Precision(10,2) is represented by the SQL column DECIMAL(10,2); no attribute is carried over.",
    "ORDER BY on the key (OrderId or CustomerId) is added to every query so that row order is deterministic; the source has no ordering, so the rows themselves are unchanged.",
    "FindOrderBuyers uses LEFT JOIN on BuyerCustomerId, so orders without a buyer yield BuyerName NULL, as the EF translation of o.Buyer!.Name does.",
    "FindOrdersPaidBy uses INNER JOIN on the required PayerCustomerId; Name is NOT NULL, so a plain equality comparison matches EF.",
    "FindOrdersShippedTo compares ShipTo_City with null-aware equality, so a null city parameter matches rows whose ShipTo_City is NULL, as C# == on strings does.",
    "Label: EF Core does not translate the expression-bodied Label getter to SQL; it is evaluated on the client after the entity is loaded, where string concatenation turns a null City into an empty string. The SQL therefore uses COALESCE(City, N'') to give the same value (for example 'Name ()'), not a NULL result.",
    "Parameters name and city are declared as non-nullable string, as the spec states; null-safe SQL is still written for city.",
    "The SQL Server string literals use the N prefix and the query relies on the session defaults given by the caller (CONCAT_NULL_YIELDS_NULL on, collation SQL_Latin1_General_CP1_CI_AS)."
  ]
}
```