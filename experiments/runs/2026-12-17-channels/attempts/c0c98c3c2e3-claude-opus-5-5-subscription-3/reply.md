FILE: Shop.cs | CSharpEntity
```csharp
namespace Shop;

public class Customer
{
    public int CustomerId { get; set; }

    public string Name { get; set; } = null!;

    public string? City { get; set; }

    // Not a column: computed on the client, as in the source model.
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

    public int? BuyerCustomerId { get; set; }

    public int PayerCustomerId { get; set; }

    public string? ShipTo_Street
    {
        get => ShipTo.Street;
        set => ShipTo.Street = value;
    }

    public string? ShipTo_City
    {
        get => ShipTo.City;
        set => ShipTo.City = value;
    }

    // Navigations are not loaded by Dapper; fill them explicitly if needed.
    public Customer? Buyer { get; set; }

    public Customer? Payer { get; set; }

    // Owned type stored in the columns ShipTo_Street and ShipTo_City.
    public Address ShipTo { get; set; } = new Address();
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
            SELECT o.[OrderId] AS [OrderId], c.[Name] AS [BuyerName]
            FROM [{{schema}}].[Orders] AS o
            LEFT JOIN [{{schema}}].[Customers] AS c ON o.[BuyerCustomerId] = c.[CustomerId]
            """;

        return connection.Query(sql).ToList();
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
    public static List<dynamic> FindOrdersPaidBy(IDbConnection connection, string? name)
    {
        const string sql = """
            SELECT o.[OrderId] AS [OrderId], o.[Total] AS [Total]
            FROM [{{schema}}].[Orders] AS o
            INNER JOIN [{{schema}}].[Customers] AS c ON o.[PayerCustomerId] = c.[CustomerId]
            WHERE c.[Name] = @name
            """;

        return connection.Query(sql, new { name }).ToList();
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
    public static List<dynamic> FindOrdersShippedTo(IDbConnection connection, string? city)
    {
        const string sql = """
            SELECT o.[OrderId] AS [OrderId], o.[ShipTo_Street] AS [Street]
            FROM [{{schema}}].[Orders] AS o
            WHERE o.[ShipTo_City] = @city
               OR (o.[ShipTo_City] IS NULL AND @city IS NULL)
            """;

        return connection.Query(sql, new { city }).ToList();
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
                   CONCAT(c.[Name], N' (', c.[City], N')') AS [Label]
            FROM [{{schema}}].[Customers] AS c
            """;

        return connection.Query(sql).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude Opus 5.5 (claude-opus-5-5)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied the user's account email address as automatic context; it was ignored and is not reproduced here.",
    "The interface supplied environment information (working directory, platform, shell, OS version, current date); it was ignored."
  ],
  "assumptions": [
    "ShopContext.cs has no Dapper counterpart and is not emitted as a file, because the task forbids repository and configuration classes. Its only relevant content, the default schema, is carried into every SQL text as [{{schema}}].",
    "EF Core maps the optional navigation Order.Buyer through the shadow foreign key BuyerCustomerId and translates o.Buyer!.Name as a LEFT JOIN, so BuyerName is NULL for orders without a buyer. The translation keeps that LEFT JOIN.",
    "Order.Payer is required (non-nullable reference type with NRT, NOT NULL FK PayerCustomerId), so EF Core uses an INNER JOIN; the translation does the same.",
    "For FindOrdersPaidBy, Name is NOT NULL, so a null parameter returns no rows in both EF Core and the plain equality used here.",
    "For FindOrdersShippedTo, EF Core applies C# null semantics to the nullable column ShipTo_City against a nullable parameter: a null city matches rows whose ShipTo_City IS NULL. The translation adds an explicit IS NULL branch to reproduce this.",
    "The owned type Address is stored in the Orders table through table splitting, in the columns ShipTo_Street and ShipTo_City. Its projected member Street is returned under the name Street, as in the anonymous type of the source.",
    "Customer.Label is unmapped, so EF Core evaluates it on the client with C# string concatenation, where a null City becomes an empty string. The translation reproduces it in SQL with CONCAT, which also treats NULL as empty, and returns it under the name Label.",
    "No source query has an ordering, so no ORDER BY was added; row order is not guaranteed in either version.",
    "Query parameters are typed string? so that null values can be passed, just as in the source closures.",
    "Each static class is named <QueryName>Query, because C# forbids a member with the same name as its enclosing class; each method keeps the query name.",
    "In the entity classes, the navigation properties Buyer, Payer and ShipTo are kept under their names. Dapper does not load Buyer or Payer. ShipTo is backed by the column properties ShipTo_Street and ShipTo_City, which delegate to it. Payer was made nullable because Dapper never fills it.",
    "Customer.Label is kept as a read-only computed property, to preserve the source model; Dapper ignores it.",
    "Dapper sends string parameters as nvarchar(4000) instead of EF's nvarchar(100)/nvarchar(50). This does not change which rows are returned."
  ]
}
```