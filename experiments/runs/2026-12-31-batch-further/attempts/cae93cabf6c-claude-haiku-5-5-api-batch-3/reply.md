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
        SELECT [c].[CustomerId], [c].[Name]
        FROM [{{schema}}].[Customers] AS [c]
        WHERE [c].[City] = @city OR ([c].[City] IS NULL AND @city IS NULL)
        """;

    public static List<dynamic> FindCustomersInCity(IDbConnection connection, string? city)
    {
        return connection.Query<dynamic>(Sql, new { city }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact model version not stated in this conversation)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "ShopContext.cs has no counterpart in the translation: Dapper has no context, and the default schema is written into every SQL text as [{{schema}}].",
    "The table is [{{schema}}].[Customers]; the query reads CustomerId and Name and filters on City.",
    "The EF comparison c.City == city uses null semantics, so the SQL is [City] = @city OR ([City] IS NULL AND @city IS NULL). With a null city, the query returns the customers whose City is NULL, as EF does.",
    "The parameter city is typed string? so that null can be passed; the spec's 'a string' is read as the type of the value, and null is accepted.",
    "The query has no ORDER BY, because the source LINQ has no OrderBy; the row order is therefore unspecified, as in the source.",
    "The query class is named FindCustomersInCityQuery, because C# forbids a member with the same name as its enclosing class; the public static method is FindCustomersInCity.",
    "The query returns List<dynamic>, because the source projection is anonymous; the dynamic rows carry the members CustomerId and Name.",
    "Customer.Label is an expression-bodied getter-only property with no column and is not mapped by EF, so it is left out of the Customer entity.",
    "Customer entity: CustomerId is int, Name is non-nullable string (NOT NULL column), City is nullable string (NULL column).",
    "Order entity: OrderId int, Total decimal (DECIMAL(10,2)), BuyerCustomerId int? and PayerCustomerId int (the foreign-key columns, which are shadow properties in EF and are given as properties here), and ShipTo of type Address.",
    "The navigations Order.Buyer and Order.Payer are left out of the Order entity, because they are relations, not columns; Dapper does not fill them.",
    "Address is an owned type with no table of its own; its columns ShipTo_Street and ShipTo_City live in the Orders table. Dapper does not map them into ShipTo automatically, so any future query over Orders must alias the columns or use multi-mapping. No query in the input reads Orders.",
    "Each entity class is placed in its own file, named after the class; the entity files need no using directives.",
    "No command timeout, type handler or type map is configured, as the environment states."
  ]
}
```