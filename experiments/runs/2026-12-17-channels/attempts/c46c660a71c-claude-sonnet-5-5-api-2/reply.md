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
SELECT c.[CustomerId], c.[Name]
FROM [{{schema}}].[Customers] AS c
WHERE c.[City] = @city OR (c.[City] IS NULL AND @city IS NULL)";

        return connection.Query(sql, new { city }).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude (Anthropic); exact version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The EF DbContext (ShopContext.cs) has no Dapper counterpart, so it produces no file. Its default schema is applied by writing {{schema}} in the SQL text.",
    "The owned type Address is stored in the Orders table as the columns ShipTo_Street and ShipTo_City. In the Order entity I flattened it into the properties ShipTo_Street and ShipTo_City. The Address class is kept but is not used by any query.",
    "The navigation properties Order.Buyer, Order.Payer and Order.ShipTo are replaced by the foreign key columns BuyerCustomerId (int?) and PayerCustomerId (int) and the flattened ShipTo_* properties, because Dapper does not map navigations without multi-mapping.",
    "Customer.Label is a computed get-only property and not a column. I kept it, and Dapper ignores it.",
    "The data annotations ([MaxLength], [Precision], [Owned]) are dropped because Dapper does not use them.",
    "The parameter city is declared as string? so that a null value is allowed. The WHERE clause adds an IS NULL branch so that a null city behaves as in EF Core, where City == null becomes IS NULL. For non-null values it is a plain equality comparison.",
    "The query returns List<dynamic> with the columns CustomerId and Name, matching the projection of the source query.",
    "The query class is named FindCustomersInCityQuery, so it does not clash with the method name FindCustomersInCity.",
    "No tool, search or extra context was used or supplied."
  ]
}
```