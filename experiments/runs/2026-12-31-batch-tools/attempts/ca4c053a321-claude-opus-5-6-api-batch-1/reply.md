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

    // The columns of the owned Address; they read and write ShipTo.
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

    // Not columns: Dapper leaves these to the code that loads them.
    public Customer? Buyer { get; set; }

    public Customer Payer { get; set; } = null!;

    public Address ShipTo { get; set; } = new();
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
        const string sql = """
            SELECT [c].[CustomerId], [c].[Name]
            FROM [{{schema}}].[Customers] AS [c]
            WHERE [c].[City] = @city OR ([c].[City] IS NULL AND @city IS NULL)
            """;

        return connection.Query<dynamic>(sql, new { city }).ToList();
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
    "The parameter city may be null. Entity Framework Core compares with C# null semantics, so a null city returns the customers whose City is NULL; the SQL text does this explicitly.",
    "The source query has no ordering, so the translation adds no ORDER BY and the order of the rows is not defined.",
    "ShopContext has no counterpart in Dapper and is left out; its default schema is written in the SQL text as {{schema}}.",
    "MaxLength, Precision and Owned are dropped: Dapper reads no such mapping, and the tables already exist.",
    "Order gains the properties BuyerCustomerId, PayerCustomerId, ShipTo_Street and ShipTo_City, named after the columns, because Dapper maps columns to members by name. The two ShipTo_ properties delegate to the ShipTo object.",
    "Order.Buyer and Order.Payer are kept, but Dapper does not fill them from a plain row; a query that needs them has to load them, for example with multi-mapping.",
    "Order.ShipTo is initialised to an empty Address, so it is never null after a row is read, even where both of its columns are NULL.",
    "Customer.Label is a computed property without a setter, as in the source, and is not a column.",
    "The static class of the query is named FindCustomersInCityQuery because a C# class cannot contain a method with its own name."
  ]
}
```