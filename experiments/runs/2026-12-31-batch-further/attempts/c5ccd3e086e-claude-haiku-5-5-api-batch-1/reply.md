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

    public int? BuyerCustomerId { get; set; }

    public int PayerCustomerId { get; set; }

    public string? ShipTo_Street { get; set; }

    public string? ShipTo_City { get; set; }
}
```
FILE: FindCustomersInCity.query.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindCustomersInCityQuery
{
    private const string Sql = """
        SELECT [c].[CustomerId], [c].[Name]
        FROM [{{schema}}].[Customers] AS [c]
        WHERE ([c].[City] = @city OR ([c].[City] IS NULL AND @city IS NULL))
        """;

    public static List<dynamic> FindCustomersInCity(IDbConnection connection, string? city)
    {
        return connection.Query(Sql, new { city }).ToList();
    }
}
```
REPORT:
```json
{
  "model": "Claude (Anthropic); the exact model version is not reported by my interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The query method is FindCustomersInCity, as the file name requires. Its enclosing class is FindCustomersInCityQuery, because a member cannot share the name of its enclosing type.",
    "The city comparison is null-safe, (City = @city OR (City IS NULL AND @city IS NULL)), which is how EF Core compares a nullable column with a possibly null string parameter. For a non-null city it is an ordinary equality test, and for a null city it matches the rows whose City is NULL.",
    "The projection has no ORDER BY, as the EF source has none. Row order is therefore whatever SQL Server returns, as with the source query.",
    "The result is List<dynamic> with the members CustomerId and Name, produced by Dapper's non-generic Query and materialized with ToList().",
    "The Customer.Label computed property is not translated, because it is not a column and the entity rule requires properties with a getter and a setter.",
    "Order.Buyer, Order.Payer and Order.ShipTo are flattened into the columns BuyerCustomerId, PayerCustomerId, ShipTo_Street and ShipTo_City, because Dapper does not populate navigation or nested objects without multi-mapping. Order.ShipTo_Street and ShipTo_City are therefore named after the columns.",
    "The Address class is kept as a plain class for the owned type. No query uses it, and Order does not reference it.",
    "The EF attributes [MaxLength] and [Precision] and the [Owned] attribute are dropped, because they carry no meaning for Dapper and the DDL defines the column types.",
    "ShopContext is not translated into a file. Its DbSet properties and HasDefaultSchema call have no Dapper counterpart, and the rules forbid a repository class or configuration. The schema placeholder is written into the SQL text.",
    "The table name is written as [{{schema}}].[Customers], and the column aliases follow the default EF Core naming.",
    "The city parameter is passed as a string, which Dapper sends as nvarchar, matching the NVARCHAR columns. No DbString is used, and the default collation CI_AS governs the equality, as it does for the EF source.",
    "The method uses the connection it is given and opens or closes nothing. The command timeout is the caller's responsibility."
  ]
}
```