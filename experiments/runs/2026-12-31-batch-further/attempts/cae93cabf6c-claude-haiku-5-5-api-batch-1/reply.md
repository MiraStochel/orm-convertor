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
    public static List<dynamic> FindCustomersInCity(IDbConnection connection, string? city)
    {
        const string sql = """
            SELECT [c].[CustomerId], [c].[Name]
            FROM [{{schema}}].[Customers] AS [c]
            WHERE (@city IS NULL AND [c].[City] IS NULL) OR [c].[City] = @city
            """;

        return connection.Query<dynamic>(sql, new { city }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic large language model); exact version not stated by my interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "ShopContext.cs has no Dapper counterpart: the DbContext, the DbSet properties and HasDefaultSchema are dropped; the schema is written as {{schema}} in the SQL text, as the rules require.",
    "Customer is mapped to [{{schema}}].[Customers] with the columns CustomerId, Name and City. The computed property Label is not a column and is not mapped, as EF Core does not map a getter-only property by convention. The navigations Buyer and Payer are not columns and are omitted.",
    "Order is mapped to the columns of [{{schema}}].[Orders]: OrderId, Total, BuyerCustomerId, PayerCustomerId and the flattened owned-type columns ShipTo_Street and ShipTo_City. Order.ShipTo is not a Dapper-mappable member, so its values are carried by the flattened ShipTo_ properties; the Order class has no navigation properties.",
    "Address is kept as a plain class with Street and City, the owned type of the input; no query maps it, because the owned-type columns are read as the flattened ShipTo_ properties of Order.",
    "The query FindCustomersInCity returns dynamic rows with the members CustomerId and Name, as the anonymous projection of the source does. The method is in the class FindCustomersInCityQuery, because a class cannot have a member of its own name.",
    "The parameter city is a nullable string. EF Core translates a comparison with a null parameter as an IS NULL test; the translation reproduces that with (@city IS NULL AND [City] IS NULL) OR [City] = @city. For a non-null city this is equal to [City] = @city, and for a null city it selects the rows whose City is NULL.",
    "The source has no ordering, so the SQL has no ORDER BY; the order of the rows is unspecified in both the source and the translation, and only the set of rows is guaranteed to be the same.",
    "The SQL uses the collation and comparison behaviour of the database for the equality test, as EF Core does; no case or trailing-space handling is added.",
    "No command timeout, transaction or type handler is set in the method; the caller supplies them as the environment states.",
    "The entity files carry no using directives, since they need none; the query file carries using Dapper and using System.Data, and the implicit usings supply System.Collections.Generic and System.Linq for List<dynamic> and ToList()."
  ]
}
```