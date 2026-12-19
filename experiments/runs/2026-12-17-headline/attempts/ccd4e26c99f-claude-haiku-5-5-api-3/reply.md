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
        const string sql = """
            SELECT o.OrderId, c.Name AS BuyerName
            FROM [{{schema}}].[Orders] AS o
            LEFT JOIN [{{schema}}].[Customers] AS c ON c.CustomerId = o.BuyerCustomerId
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
            WHERE o.ShipTo_City = @city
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
            SELECT c.CustomerId,
                   c.Name + N' (' + COALESCE(c.City, N'') + N')' AS Label
            FROM [{{schema}}].[Customers] AS c
            """;

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact model version not stated",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Table names follow the DbSet property names: [{{schema}}].[Customers] and [{{schema}}].[Orders].",
    "Column names follow EF Core conventions: Customers(CustomerId, Name, City); Orders(OrderId, Total, BuyerCustomerId, PayerCustomerId, ShipTo_Street, ShipTo_City). The owned type Address is stored in the Orders table with the navigation-prefixed column names.",
    "Buyer is optional, so FindOrderBuyers uses a LEFT JOIN and BuyerName is NULL for orders without a buyer. Payer is required, so FindOrdersPaidBy uses an INNER JOIN on the non-null foreign key.",
    "ShipTo is an owned type stored in the same table, so FindOrdersShippedTo reads ShipTo_City and ShipTo_Street directly with no join; the Street alias matches the projection member name.",
    "Customer.Label is not mapped to a column (get-only computed property). FindCustomerLabels computes it in T-SQL as Name + ' (' + COALESCE(City, '') + ')', which matches C# string concatenation where a null City contributes nothing.",
    "The source queries have no OrderBy, so row order is not defined by the source; the translations also have no ORDER BY. Row comparison is assumed to be order-insensitive or to produce the same order.",
    "In FindOrdersPaidBy the parameter name is assumed to be non-null. EF Core and Dapper may treat a null parameter differently in an equality comparison, and this translation does not add null-handling.",
    "ShopContext produces no file: its only effective content (HasDefaultSchema) is carried into the schema placeholder of every SQL text, and the rules forbid a repository class or configuration.",
    "The class holding each query method is named <QueryName>Query (for example FindOrderBuyersQuery), because C# does not allow a member to have the same name as its enclosing type.",
    "Entity classes keep the input's property names and shapes without EF attributes. Customer.Label is omitted because it is not a column. Navigation properties (Buyer, Payer) and the owned ShipTo are kept as properties but are not populated by Dapper's flat column mapping; the queries return dynamic rows and do not use these classes.",
    "Queries return List<dynamic> because each source query returns a projection. Dapper's dynamic rows expose the aliases OrderId, BuyerName, Total, Street, CustomerId and Label as members.",
    "The connection is assumed to be open and in a state suitable for querying; no transaction is opened by the translated methods.",
    "The implicit usings System, System.Collections.Generic and System.Linq supply List<T>, ToList() and the rest; only System.Data and Dapper are imported explicitly."
  ]
}
```