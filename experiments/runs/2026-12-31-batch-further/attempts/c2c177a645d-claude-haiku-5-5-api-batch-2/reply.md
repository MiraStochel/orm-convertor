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

FILE: FindCustomersInCity.query.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindCustomersInCityQuery
{
    public static List<dynamic> FindCustomersInCity(IDbConnection connection, string? city)
    {
        const string sql = @"
            SELECT c.CustomerId AS CustomerId, c.Name AS Name
            FROM [{{schema}}].[Customers] AS c
            WHERE c.City = @city OR (c.City IS NULL AND @city IS NULL)";

        return connection.Query(sql, new { city }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); the exact version is not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The query method is FindCustomersInCity, as the rules require. Its class is named FindCustomersInCityQuery, because a C# member cannot have the same name as its enclosing type.",
    "The parameter city is typed string? because the source comparison can receive null. EF Core's null semantics for a nullable column compared with a nullable parameter make a null city match rows whose City is NULL. The SQL reproduces this with 'c.City = @city OR (c.City IS NULL AND @city IS NULL)'.",
    "The source has no ordering, so the SQL has no ORDER BY. Row order is therefore not guaranteed, as in the source.",
    "The query returns List<dynamic> with the columns CustomerId and Name, the members of the source projection.",
    "The table is written as [{{schema}}].[Customers] in the SQL text, with the schema placeholder kept unchanged.",
    "ShopContext.cs is not translated into a file. Its DbSet properties and OnModelCreating have no Dapper counterpart under the allowed roles (CSharpEntity and CSharpQuery), and the schema is carried by the {{schema}} placeholder in the SQL text.",
    "Customer.Label is a computed read-only property without a column, so it is not mapped by EF Core and is omitted from the entity class.",
    "Customer keeps CustomerId, Name and City, typed after the columns Customers.CustomerId, Customers.Name and Customers.City. Name is non-nullable, as its column is NOT NULL, and City is string?, as its column is NULL.",
    "Order keeps OrderId, Total (decimal, precision 10,2 from the Precision attribute, which Dapper does not use) and the foreign key columns BuyerCustomerId (int?, because Buyer is nullable) and PayerCustomerId (int), named after the EF Core convention.",
    "Navigation properties Buyer and Payer are not columns, so they are omitted. The owned type Address is flattened into the columns ShipTo_Street and ShipTo_City of Orders, which Order carries as properties of the same names. The Address class is kept as a plain class; Dapper does not map it from Orders.",
    "EF Core attributes (MaxLength, Owned, Precision, Table, Key, PrimaryKey) are dropped, since Dapper does not use them. The table and column facts they describe are kept through the entity types and the SQL text.",
    "Entity files use no using directives, because they need none. The query file uses only System.Data and Dapper. System, System.Collections.Generic and System.Linq are supplied by the caller and are not repeated.",
    "No Dapper settings, type handlers or type maps are set, as the environment requires. The command timeout is not set in the code, and the caller's configuration applies."
  ]
}
```