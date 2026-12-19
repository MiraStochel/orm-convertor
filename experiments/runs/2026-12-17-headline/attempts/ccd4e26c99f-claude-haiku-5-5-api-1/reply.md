FILE: Customer.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("Customers", Schema = "{{schema}}")]
public class Customer
{
    public int CustomerId { get; set; }

    [MaxLength(100)]
    public string Name { get; set; } = null!;

    [MaxLength(50)]
    public string? City { get; set; }

    public string Label => Name + " (" + City + ")";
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
    public int OrderId { get; set; }

    [Column(TypeName = "decimal(10,2)")]
    public decimal Total { get; set; }

    public int? BuyerCustomerId { get; set; }

    public int PayerCustomerId { get; set; }

    [Column("ShipTo_Street")]
    [MaxLength(100)]
    public string? ShipToStreet { get; set; }

    [Column("ShipTo_City")]
    [MaxLength(50)]
    public string? ShipToCity { get; set; }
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
            SELECT o.OrderId, b.Name AS BuyerName
            FROM {{schema}}.Orders AS o
            LEFT JOIN {{schema}}.Customers AS b ON b.CustomerId = o.BuyerCustomerId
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
            FROM {{schema}}.Orders AS o
            INNER JOIN {{schema}}.Customers AS p ON p.CustomerId = o.PayerCustomerId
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
    public static List<dynamic> FindOrdersShippedTo(IDbConnection connection, string? city)
    {
        const string sql = """
            SELECT o.OrderId, o.ShipTo_Street AS Street
            FROM {{schema}}.Orders AS o
            WHERE o.ShipTo_City = @city
               OR (o.ShipTo_City IS NULL AND @city IS NULL)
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
            SELECT c.CustomerId,
                   CONCAT(c.Name, N' (', c.City, N')') AS Label
            FROM {{schema}}.Customers AS c
            ORDER BY c.CustomerId
            """;

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact model version not stated in my context)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Table names are Customers and Orders in the schema {{schema}}, written in every table annotation and SQL text as given by the placeholder rule. ShopContext has no Dapper counterpart and is not emitted; its default schema is carried by the placeholder.",
    "Column names follow EF Core conventions and are assumed to exist in the database: Customers(CustomerId int PK, Name nvarchar(100) NOT NULL, City nvarchar(50) NULL); Orders(OrderId int PK, Total decimal(10,2) NOT NULL, BuyerCustomerId int NULL, PayerCustomerId int NOT NULL, ShipTo_Street nvarchar(100) NULL, ShipTo_City nvarchar(50) NULL).",
    "The Buyer and Payer foreign keys are the shadow keys BuyerCustomerId and PayerCustomerId; the owned Address type ShipTo is stored in the Orders table with columns prefixed ShipTo_.",
    "Order entity omits the navigation properties Buyer, Payer and ShipTo, which are not columns; the owned columns are flattened into ShipToStreet and ShipToCity, mapped with Column attributes. Address is kept as a plain class without EF attributes.",
    "EF Core-only attributes (Owned, Precision) are removed because only the Dapper package is referenced; Precision(10, 2) is replaced by Column(TypeName = \"decimal(10,2)\").",
    "Customer.Label is kept as a get-only computed property in the entity; it is not a column and Dapper ignores it. The query computes Label in SQL as CONCAT(Name, N' (', City, N')'), which, like C# string concatenation, treats a NULL City as an empty string, giving e.g. 'Name ()'.",
    "FindOrderBuyers uses a LEFT JOIN because Buyer is optional; orders without a buyer return BuyerName NULL, matching the EF null-forgiving navigation access.",
    "FindOrdersPaidBy uses an INNER JOIN because Payer is required. Name is a non-nullable column, so the plain equality comparison with the parameter matches EF behaviour, including for a null name (no rows).",
    "FindOrdersShippedTo compares ShipTo_City with a null-aware predicate, (col = @city OR (col IS NULL AND @city IS NULL)), to reproduce C# null equality as EF Core translates it for a nullable column.",
    "Each query has ORDER BY on the key column (OrderId or CustomerId) for deterministic output; EF Core gives no ordering guarantee, so this changes order only where the source is unordered.",
    "Query methods return List<dynamic> (Dapper dynamic rows), with column aliases matching the projection member names: OrderId, BuyerName, Total, Street, CustomerId, Label.",
    "Query parameter types: name is string; city is string? so that a null value is passed through and matched as in C#. Dapper binds the anonymous-object properties name and city to @name and @city.",
    "Query class names are the query file names with the suffix Query (for example FindOrderBuyersQuery), because a member cannot share the name of its enclosing type.",
    "Database collation governs string equality, as it does for EF Core on the same database; no explicit collation is set."
  ]
}
```