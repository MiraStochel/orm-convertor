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
    public static List<dynamic> FindOrdersPaidBy(IDbConnection connection, string? name)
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
    public static List<dynamic> FindOrdersShippedTo(IDbConnection connection, string? city)
    {
        const string sql = """
            SELECT o.OrderId, o.ShipTo_Street AS Street
            FROM [{{schema}}].[Orders] AS o
            WHERE (o.ShipTo_City = @city OR (o.ShipTo_City IS NULL AND @city IS NULL))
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
                   c.Name + N' (' + ISNULL(c.City, N'') + N')' AS Label
            FROM [{{schema}}].[Customers] AS c
            """;

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude, a large language model by Anthropic (exact version not stated by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Table names are the DbSet property names: Customers and Orders, both in schema {{schema}} as written in every SQL text and bracketed.",
    "Column names follow EF Core conventions: Customers(CustomerId, Name, City); Orders(OrderId, Total, BuyerCustomerId, PayerCustomerId, ShipTo_Street, ShipTo_City). The Buyer foreign key is BuyerCustomerId (nullable), the Payer foreign key is PayerCustomerId (not null), and Address is owned by Order and stored in the Orders table with the ShipTo_ prefix.",
    "Name is nvarchar(100) not null; City is nvarchar(50) nullable; Total is decimal(10,2); ids are int.",
    "ShopContext has no Dapper counterpart: its HasDefaultSchema call is realised by writing {{schema}} in every SQL text, so no file was produced for ShopContext.cs. No repository, configuration or connection string was written.",
    "Entity classes are plain classes in Shop.cs with the column properties only. Navigation properties and the computed Label property are not mapped by EF and are not written. Order exposes the owned Address columns as flat ShipTo_Street and ShipTo_City properties; Address is kept as a plain class with Street and City. The entity classes are not used by the query methods, which return dynamic rows.",
    "Query classes are named with the suffix Query (for example FindOrderBuyersQuery) because a member cannot carry the name of its enclosing class; the method names equal the query file names without the .query.cs suffix.",
    "FindOrderBuyers: the optional Buyer navigation becomes a LEFT JOIN, so every order appears and BuyerName is null when there is no buyer.",
    "FindOrdersPaidBy: the required Payer navigation becomes an INNER JOIN; the comparison to name uses the SQL equality of the non-nullable Name column, so a null name yields no rows, as in EF Core.",
    "FindOrdersShippedTo: the comparison on the nullable ShipTo_City uses a null-safe form, so a null city matches rows whose ShipTo_City is null, which is what EF Core produces for a comparison with a null value. The projection member Street is aliased accordingly.",
    "The parameters name and city are typed string? so that a null value can be passed; Dapper sends them as nvarchar parameters.",
    "FindCustomerLabels: the EF Core projection of Label is evaluated on the client from Name and City. C# string concatenation treats a null City as an empty string, so the SQL uses ISNULL(City, N'') to produce the same text, for example 'Alice ()' for a customer without a city.",
    "No ORDER BY clause is written because the source queries have no ordering; the row order is therefore unspecified, and the caller should compare the rows as a set or order them itself.",
    "The queries are plain SELECT statements with no transaction, so they run under READ COMMITTED as the caller environment states.",
    "Query methods return List<dynamic> from connection.Query<dynamic>, with DBNull mapped to null by Dapper's default settings."
  ]
}
```