FILE: Shop.cs | CSharpEntity
```csharp
namespace Shop;

public class Customer
{
    public int CustomerId { get; set; }

    public string Name { get; set; } = null!;

    public string? City { get; set; }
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

    public string? ShipTo_Street { get; set; }

    public string? ShipTo_City { get; set; }

    public Customer? Buyer { get; set; }

    public Customer Payer { get; set; } = null!;

    public Address ShipTo { get; set; } = null!;
}
```

FILE: FindOrderBuyers.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindOrderBuyersQuery
{
    public static List<dynamic> FindOrderBuyers(IDbConnection connection)
    {
        const string sql = """
            SELECT [o].[OrderId], [c].[Name] AS [BuyerName]
            FROM [{{schema}}].[Orders] AS [o]
            LEFT JOIN [{{schema}}].[Customers] AS [c] ON [o].[BuyerCustomerId] = [c].[CustomerId]
            """;

        return connection.Query<dynamic>(sql).AsList();
    }
}
```

FILE: FindOrdersPaidBy.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindOrdersPaidByQuery
{
    public static List<dynamic> FindOrdersPaidBy(IDbConnection connection, string? name)
    {
        const string sql = """
            SELECT [o].[OrderId], [o].[Total]
            FROM [{{schema}}].[Orders] AS [o]
            INNER JOIN [{{schema}}].[Customers] AS [c] ON [o].[PayerCustomerId] = [c].[CustomerId]
            WHERE [c].[Name] = @name
            """;

        return connection.Query<dynamic>(sql, new { name }).AsList();
    }
}
```

FILE: FindOrdersShippedTo.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindOrdersShippedToQuery
{
    public static List<dynamic> FindOrdersShippedTo(IDbConnection connection, string? city)
    {
        const string sql = """
            SELECT [o].[OrderId], [o].[ShipTo_Street] AS [Street]
            FROM [{{schema}}].[Orders] AS [o]
            WHERE [o].[ShipTo_City] = @city
               OR ([o].[ShipTo_City] IS NULL AND @city IS NULL)
            """;

        return connection.Query<dynamic>(sql, new { city }).AsList();
    }
}
```

FILE: FindCustomerLabels.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindCustomerLabelsQuery
{
    public static List<dynamic> FindCustomerLabels(IDbConnection connection)
    {
        const string sql = """
            SELECT [c].[CustomerId], CONCAT([c].[Name], N' (', [c].[City], N')') AS [Label]
            FROM [{{schema}}].[Customers] AS [c]
            """;

        return connection.Query<dynamic>(sql).AsList();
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
    "The interface supplied a system reminder with the user's email address (userEmail). It was ignored and is not reproduced here.",
    "The interface supplied an environment description: working directory, platform, shell, OS version, model name and current date. It was ignored except for the model name used in this report."
  ],
  "assumptions": [
    "Query files are named <QueryName>.cs, without the '.query' infix, so each file name ends in the '.cs' extension of the CSharpQuery role. Each method keeps the query name. Each containing static class is named <QueryName>Query so that it does not clash with the method name.",
    "ShopContext.cs has no Dapper counterpart. The rules forbid repository classes and configuration, so it is not emitted. Its default schema is applied as [{{schema}}] in every SQL text.",
    "EF's shadow foreign keys for the navigations Buyer and Payer follow the convention <navigation><principal key>, i.e. BuyerCustomerId and PayerCustomerId. The entity exposes them as scalar properties.",
    "The owned type Address maps by table splitting to ShipTo_Street and ShipTo_City. Order exposes these columns as scalar properties ShipTo_Street and ShipTo_City, because Dapper's default mapping needs the column spelling. The class Address and the navigation properties Buyer, Payer and ShipTo are kept for multi-mapping, and plain Query<Order> leaves them unset.",
    "Customer.Label is a get-only, unmapped computed property, while the entity rules require get/set properties named after columns. It is therefore left out of the entity class.",
    "EF client-evaluates Label (Name + \" (\" + City + \")\"), and C# concatenation treats a null City as an empty string. The SQL reproduces this with CONCAT, which also treats NULL as an empty string.",
    "o.Buyer!.Name on the optional navigation Buyer (nullable FK) translates in EF to a LEFT JOIN. BuyerName is NULL for orders without a buyer.",
    "o.Payer.Name on the required navigation Payer translates to an INNER JOIN.",
    "EF compares the nullable column ShipTo_City with the nullable parameter city using C# null semantics, so a null city matches rows whose ShipTo_City is NULL. The SQL reproduces this with an explicit IS NULL branch.",
    "For name, the compared column Name is NOT NULL, so a plain equality returns no rows for a null name. This is the same result EF gives.",
    "Parameters name and city are declared as string? so that a null value is accepted without a compiler warning. They are passed as plain strings, so Dapper sends nvarchar(4000), or nvarchar(max) for longer values. A size-limited DbString is not used, because it could truncate the value and change the result.",
    "The source queries have no ordering, so no ORDER BY is added. Rows are assumed to be compared regardless of order.",
    "Projection column names match the anonymous-type member names: OrderId, BuyerName, Total, Street, CustomerId and Label. Rows are returned as List<dynamic> via Query<dynamic>(...).AsList()."
  ]
}
```