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

    public Customer? Buyer { get; set; }

    public Customer Payer { get; set; } = null!;

    public Address ShipTo { get; set; } = null!;
}
```

FILE: FindCustomersInCity.query.cs | CSharpQuery

```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindCustomersInCityQuery
{
    private const string Sql = """
SELECT [c].[CustomerId] AS [CustomerId], [c].[Name] AS [Name]
FROM {{schema}}.[Customers] AS [c]
WHERE [c].[City] = @city
""";

    public static List<dynamic> FindCustomersInCity(IDbConnection connection, string city)
    {
        return new List<dynamic>(connection.Query<dynamic>(Sql, new { city }));
    }
}
```

REPORT:

```json
{
  "model": "Anthropic Claude (the model behind this interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Only the excerpts of the Dapper documentation contained in the message were used; nothing else was consulted and no tool of any kind (search, browsing, code execution, file access) was used or invoked by me or by my interface.",
    "ShopContext.cs is EF Core infrastructure (DbContext, DbSet, OnModelCreating/HasDefaultSchema) and has no Dapper counterpart: the schema it configured ({{schema}}) is instead written into every table reference of the translation, and no configuration, repository or connection code was produced, as the rules require.",
    "Customer keeps CustomerId, Name and City as columns of {{schema}}.[Customers]; the read-only computed member Label is kept for fidelity to the input and is ignored by Dapper's mapper (Dapper only fills settable members).",
    "Address is an owned type in EF and is not a table of its own: its properties map the columns ShipTo_Street and ShipTo_City of {{schema}}.[Orders]. Since Dapper has no column-prefix or owned-type mapping, Order additionally carries the scalar properties BuyerCustomerId, PayerCustomerId, ShipTo_Street and ShipTo_City named exactly after those columns, while the input's navigation members Buyer, Payer and ShipTo are kept alongside them (they stay null unless a query fills them by multi-mapping). No query in the input reads Orders, so this only affects the shape of the entity class, not any result set.",
    "The [MaxLength] and [Precision] data annotations were dropped: Dapper sends a .NET string as nvarchar and maps decimal to/from DECIMAL(10,2) without length or scale metadata, so rows and values are unaffected.",
    "The query file's static class is named FindCustomersInCityQuery and holds the method FindCustomersInCity: a member may not carry the same name as its enclosing type (C# error CS0542), so the method takes the name the query file dictates and the holder class a distinct one.",
    "FindCustomersInCity returns List<dynamic>, the projection { CustomerId, Name } being anonymous in the source; Dapper's dynamic rows expose the columns under exactly those names with their SQL types (int, nvarchar).",
    "The result is materialized with new List<dynamic>(...) instead of .ToList() so that the file does not depend on any LINQ using directive beyond what the caller supplies; the only explicit usings are System.Data (IDbConnection) and Dapper (Query extension).",
    "The WHERE clause mirrors EF Core's translation of c.City == city: a single parameter @city compared for equality with the City column, passed as a string so that Dapper sends nvarchar and the comparison is not affected by the nvarchar(50) column type. A null city parameter therefore yields no rows, as in the source.",
    "SQL Server identifiers are bracket-quoted and the schema placeholder {{schema}} is written literally in the SQL text, to be replaced with the real schema before compilation; the connection, command timeout and isolation level are those of the caller and are neither configured nor changed here."
  ]
}
```