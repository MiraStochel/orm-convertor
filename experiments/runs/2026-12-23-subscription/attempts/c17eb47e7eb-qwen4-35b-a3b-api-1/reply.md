FILE: Shop.cs | CSharpEntity

```csharp
namespace Shop;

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

public static class FindOrderBuyersQuery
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

public static class FindOrdersPaidByQuery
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

public static class FindOrdersShippedToQuery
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

public static class FindCustomerLabelsQuery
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
  "model": "Claude (Anthropic); the interface disclosed no more specific model name or version",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The query method keeps the name of its query file (FindOrderBuyers, FindOrdersPaidBy, FindOrdersShippedTo, FindCustomerLabels), because the caller looks the method up by the query name; the enclosing static class therefore carries a different name, the query name plus the suffix 'Query' (FindOrderBuyersQuery, ...), since C# forbids a member whose name equals its enclosing type's name (CS0542). The file names stay as the input has them.",
    "ShopContext.cs has no Dapper counterpart: a DbContext, DbSet and OnModelCreating configuration are not Dapper constructs, the roles offered are only CSharpEntity and CSharpQuery, and repositories/configuration/connection strings are forbidden. It is not translated; the schema {{schema}} is written literally into every SQL text in place of modelBuilder.HasDefaultSchema.",
    "Entity classes are plain classes: EF-only and metadata-only attributes were dropped ([Owned], [MaxLength], [Precision]) and no [Table] attributes were added, since Dapper matches columns by name and no EF mapping metadata is available or used. The schema appears only in the SQL texts.",
    "Customer.Label is a computed CLR member with no backing column and the Customers table has no Label column, so it is reproduced in SQL as CONCAT(Name, N' (', City, N')'), which - like .NET string concatenation - turns a NULL City into an empty string ('Bob ()'), whereas '+' under CONCAT_NULL_YIELDS_NULL would yield NULL. Name is NOT NULL, so no other null case exists.",
    "Order.Buyer is an optional navigation (nullable FK BuyerCustomerId), so FindOrderBuyers uses a LEFT JOIN and BuyerName is NULL for orders without a buyer, as EF Core does for an optional navigation in a projection; the '!' in o.Buyer!.Name is compile-time only and changes no row.",
    "Order.Payer is a required navigation (= null!, NOT NULL FK PayerCustomerId), so FindOrdersPaidBy joins Orders to Customers on PayerCustomerId with an INNER JOIN and filters c.Name = @name; because the FK is NOT NULL this returns the same rows EF's translation returns.",
    "The owned type Address is stored flattened in Orders, so o.ShipTo.Street reads ShipTo_Street and o.ShipTo.City = @city reads ShipTo_City, with T-SQL comparison semantics (a NULL ShipTo_City never matches), as EF Core translates it.",
    "Every source query projects an anonymous type, so each method returns List<dynamic> and the column aliases are the anonymous-type member names (OrderId, BuyerName, Total, Street, CustomerId, Label).",
    "Parameters are passed with Dapper's anonymous-object syntax as @name and @city (sent as NVARCHAR, matching the parameter types and column types); comparison uses the columns' CI_AS collation, as in the source.",
    "No ORDER BY was added, mirroring the source queries, which impose no ordering; the caller is assumed to compare row sets rather than an unspecified physical row order.",
    "Each method takes the open IDbConnection first and then exactly the source query's free variables (none for FindOrderBuyers and FindCustomerLabels, name for FindOrdersPaidBy, city for FindOrdersShippedTo); no type handlers, type maps or SqlMapper settings are registered."
  ]
}
```