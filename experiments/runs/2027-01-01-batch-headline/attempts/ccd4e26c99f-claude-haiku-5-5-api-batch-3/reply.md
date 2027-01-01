FILE: Customer.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("Customers", Schema = "{{schema}}")]
public class Customer
{
    [Key]
    public int CustomerId { get; set; }

    [MaxLength(100)]
    public string Name { get; set; } = null!;

    [MaxLength(50)]
    public string? City { get; set; }
}
```

FILE: Address.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;

namespace Shop;

public class Address
{
    [MaxLength(100)]
    public string? Street { get; set; }

    [MaxLength(50)]
    public string? City { get; set; }
}
```

FILE: Order.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("Orders", Schema = "{{schema}}")]
public class Order
{
    [Key]
    public int OrderId { get; set; }

    [Column(TypeName = "decimal(10,2)")]
    public decimal Total { get; set; }

    public int? BuyerCustomerId { get; set; }

    public int PayerCustomerId { get; set; }

    [MaxLength(100)]
    public string? ShipTo_Street { get; set; }

    [MaxLength(50)]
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
    private const string Sql = """
        SELECT o.OrderId, c.Name AS BuyerName
        FROM [{{schema}}].[Orders] AS o
        LEFT JOIN [{{schema}}].[Customers] AS c ON c.CustomerId = o.BuyerCustomerId
        """;

    public static List<dynamic> FindOrderBuyers(IDbConnection connection)
    {
        return connection.Query<dynamic>(Sql).ToList();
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
    private const string Sql = """
        SELECT o.OrderId, o.Total
        FROM [{{schema}}].[Orders] AS o
        INNER JOIN [{{schema}}].[Customers] AS p ON p.CustomerId = o.PayerCustomerId
        WHERE p.Name = @name
        """;

    public static List<dynamic> FindOrdersPaidBy(IDbConnection connection, string name)
    {
        return connection.Query<dynamic>(Sql, new { name }).ToList();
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
    private const string Sql = """
        SELECT o.OrderId, o.ShipTo_Street AS Street
        FROM [{{schema}}].[Orders] AS o
        WHERE (o.ShipTo_City = @city OR (o.ShipTo_City IS NULL AND @city IS NULL))
        """;

    public static List<dynamic> FindOrdersShippedTo(IDbConnection connection, string city)
    {
        return connection.Query<dynamic>(Sql, new { city }).ToList();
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
    private const string Sql = """
        SELECT c.CustomerId, CONCAT(c.Name, N' (', c.City, N')') AS Label
        FROM [{{schema}}].[Customers] AS c
        """;

    public static List<dynamic> FindCustomerLabels(IDbConnection connection)
    {
        return connection.Query<dynamic>(Sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact model version not stated by my interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "EF Core conventions were applied to infer the mapping: table Customers and table Orders in schema {{schema}}; Customer.Label is an unmapped expression-bodied property, so it is not a column; Customer.CustomerId is the primary key.",
    "Order.Buyer (optional) and Order.Payer (required) have no declared foreign key, so they map to the shadow foreign-key columns BuyerCustomerId (int, NULL) and PayerCustomerId (int, NOT NULL) in Orders.",
    "Address is an owned type of the required navigation Order.ShipTo, so its properties are flattened into Orders as ShipTo_Street nvarchar(100) and ShipTo_City nvarchar(50), both nullable; Address has no table of its own.",
    "Order.Total is decimal(10,2), as Precision(10, 2) states.",
    "ShopContext.cs has no Dapper counterpart (no DbContext, no DbSet, no model configuration); its default schema and table names are written into the SQL texts and the [Table] attributes instead. No file was produced for it, following the rule against repository classes and configuration.",
    "Navigation properties (Buyer, Payer, ShipTo) are not in the entity classes; the entity classes carry the column properties only, with the owned-type columns flattened with their ShipTo_ column names. No query returns an entity, so the entity classes are not used by the query methods.",
    "Query results are dynamic rows: each query method returns List<dynamic> built from Query<dynamic>, so column names are the aliases written in the SQL (OrderId, BuyerName, Total, Street, CustomerId, Label).",
    "Each query class is named <QueryName>Query so that it does not clash with the method of the same name (a C# member may not carry the name of its enclosing type).",
    "FindOrderBuyers uses a LEFT JOIN because Buyer is optional; orders without a buyer return BuyerName NULL, as EF does.",
    "FindOrdersPaidBy uses an INNER JOIN because Payer is required; the filter p.Name = @name uses a plain comparison because Name is a non-nullable column; the database collation SQL_Latin1_General_CP1_CI_AS makes the comparison case-insensitive in both EF and Dapper.",
    "FindOrdersShippedTo compares ShipTo_City with a null-aware condition, so that a null parameter matches null columns as EF's nullable comparison does; for non-null parameters this is an ordinary equality.",
    "FindCustomerLabels computes Label in SQL with CONCAT(Name, ' (', City, ')'); CONCAT treats a NULL City as an empty string, which matches the C# concatenation in Customer.Label (for example 'Alice ()' when City is null). EF evaluates the unmapped property on the client; the row values are the same.",
    "No ORDER BY clause was added to any query, since the EF source queries have none and do not specify an order.",
    "Bracketed schema and table names ([{{schema}}].[Orders]) are used in SQL, so that the schema name is quoted safely when it is substituted.",
    "Entity files carry [Table], [Key], [MaxLength] and [Column] attributes from System.ComponentModel.DataAnnotations(.Schema) for documentation and mapping intent; Dapper does not read them, and the queries do not depend on them."
  ]
}
```