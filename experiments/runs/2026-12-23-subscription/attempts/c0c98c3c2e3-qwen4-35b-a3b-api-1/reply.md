FILE: Shop.cs | CSharpEntity

```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("Customers", Schema = "{{schema}}")]
public class Customer
{
    public int CustomerId { get; set; }

    public string Name { get; set; } = null!;

    public string? City { get; set; }

    public string Label => Name + " (" + City + ")";
}

public class Address
{
    public string? Street { get; set; }

    public string? City { get; set; }
}

[Table("Orders", Schema = "{{schema}}")]
public class Order
{
    public int OrderId { get; set; }

    public decimal Total { get; set; }

    public Customer? Buyer { get; set; }

    public Customer Payer { get; set; } = null!;

    public Address ShipTo { get; set; } = null!;
}
```

FILE: FindOrderBuyers.query.cs | CSharpQuery

```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindOrderBuyers
{
    public static List<dynamic> FindOrderBuyers(IDbConnection connection)
    {
        const string sql = @"
SELECT [o].[OrderId] AS [OrderId],
       [c].[Name]    AS [BuyerName]
FROM {{schema}}.[Orders] AS [o]
LEFT JOIN {{schema}}.[Customers] AS [c]
       ON [o].[BuyerCustomerId] = [c].[CustomerId];";

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

FILE: FindOrdersPaidBy.query.cs | CSharpQuery

```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindOrdersPaidBy
{
    public static List<dynamic> FindOrdersPaidBy(IDbConnection connection, string name)
    {
        const string sql = @"
SELECT [o].[OrderId] AS [OrderId],
       [o].[Total]   AS [Total]
FROM {{schema}}.[Orders] AS [o]
INNER JOIN {{schema}}.[Customers] AS [c]
        ON [o].[PayerCustomerId] = [c].[CustomerId]
WHERE [c].[Name] = @name;";

        return connection.Query<dynamic>(sql, new { name }).ToList();
    }
}
```

FILE: FindOrdersShippedTo.query.cs | CSharpQuery

```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindOrdersShippedTo
{
    public static List<dynamic> FindOrdersShippedTo(IDbConnection connection, string city)
    {
        const string sql = @"
SELECT [o].[OrderId]       AS [OrderId],
       [o].[ShipTo_Street] AS [Street]
FROM {{schema}}.[Orders] AS [o]
WHERE [o].[ShipTo_City] = @city;";

        return connection.Query<dynamic>(sql, new { city }).ToList();
    }
}
```

FILE: FindCustomerLabels.query.cs | CSharpQuery

```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindCustomerLabels
{
    public static List<dynamic> FindCustomerLabels(IDbConnection connection)
    {
        const string sql = @"
SELECT [c].[CustomerId] AS [CustomerId],
       CONCAT([c].[Name], N' (', [c].[City], N')') AS [Label]
FROM {{schema}}.[Customers] AS [c];";

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Qwen (Alibaba), self-identified as Qwen3.7-Max; the interface disclosed no other model name or version",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "ShopContext.cs has no Dapper counterpart (a DbContext, DbSet and OnModelCreating configuration are not Dapper constructs, and the rules forbid repositories/configuration/connection strings), so it is not translated; the schema {{schema}} is written literally into every SQL text instead, in place of modelBuilder.HasDefaultSchema.",
    "EF-specific and metadata-only attributes were dropped: [Owned] (EF Core only, and EF is not referenced), [MaxLength], [Precision]. [Table] attributes were added to Customer and Order purely to document the schema-qualified tables; Dapper itself ignores them and matches columns by name.",
    "Customer.Label is a computed CLR member with no backing column, and the Customers table has no Label column, so the source projection must have been evaluated in memory. It is reproduced in SQL as CONCAT(Name, ' (', City, ')'), which - like .NET string concatenation - treats a NULL City as an empty string ('Bob ()'), whereas plain + would yield NULL because CONCAT_NULL_YIELDS_NULL is on. Name is NOT NULL, so no other null case exists.",
    "Order.Buyer is an optional navigation (Customer?, nullable FK BuyerCustomerId), so FindOrderBuyers uses a LEFT JOIN and BuyerName is NULL for orders without a buyer, exactly as EF Core does for an optional navigation. The '!' in o.Buyer!.Name is compile-time only and does not change the rows.",
    "Order.Payer is a required navigation (= null!, NOT NULL FK PayerCustomerId), so FindOrdersPaidBy uses an INNER JOIN; because the FK is NOT NULL this returns the same rows as any LEFT JOIN plus the equality filter EF might have emitted.",
    "The owned type Address is stored flattened in Orders, so o.ShipTo.Street reads ShipTo_Street and o.ShipTo.City = @city reads ShipTo_City; the comparison uses T-SQL semantics (a NULL ShipTo_City never matches), as EF Core translates it.",
    "Every source query projects an anonymous type, so each method returns List<dynamic>, and the column aliases were set to the anonymous-type member names (OrderId, BuyerName, Total, Street, CustomerId, Label).",
    "Parameters are passed with Dapper's anonymous-object syntax as @name and @city (sent as NVARCHAR, matching the EF parameters and the column types).",
    "No ORDER BY was added, mirroring the source queries, which impose no ordering; the caller is assumed to compare row sets (or to sort) rather than to depend on an unspecified physical row order.",
    "Each method is a public static class member named after its file, taking the open IDbConnection first and then exactly the source query's free variables (none for FindOrderBuyers and FindCustomerLabels, name for FindOrdersPaidBy, city for FindOrdersShippedTo)."
  ]
}
```