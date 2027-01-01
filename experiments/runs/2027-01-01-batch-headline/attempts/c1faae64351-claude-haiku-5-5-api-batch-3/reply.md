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

// Owned type of Order.ShipTo. Its columns are stored in the Orders table as ShipTo_Street and ShipTo_City,
// which Order carries as flat properties, because Dapper does not fill nested objects.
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
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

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

        return connection.Query(sql, new { city }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact model version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Table names follow the DbSet properties: [{{schema}}].[Customers] and [{{schema}}].[Orders].",
    "Column names follow EF Core conventions: Customer columns are CustomerId, Name, City; Order columns are OrderId, Total, BuyerCustomerId (nullable, from optional Buyer), PayerCustomerId (required, from Payer), ShipTo_Street and ShipTo_City (owned Address type, navigation name plus underscore plus property name).",
    "Customer.Label is a read-only computed property with no backing field, so EF Core does not map it to a column; it is omitted from the entity class.",
    "Address is an owned type with no table of its own; its columns live in Orders. The Address class is kept as written, but Order carries the owned columns as flat properties ShipTo_Street and ShipTo_City, because Dapper cannot populate nested objects. Buyer, Payer and ShipTo navigation properties are replaced by their foreign-key and flat columns for the same reason.",
    "ShopContext.cs configures only the default schema and the DbSets; it has no Dapper equivalent and is not translated, since the rules allow no repository class or configuration.",
    "The EF Core query has no OrderBy, so the Dapper SQL has none either; row order is unspecified in both, as in the source.",
    "EF Core translates a comparison with a null captured string to IS NULL. The SQL reproduces that with (@city IS NULL AND City IS NULL) OR City = @city. Under ANSI_NULLS on, the second branch yields no rows for a null city, so the result matches EF Core for both null and non-null values.",
    "Equality uses the column collation SQL_Latin1_General_CP1_CI_AS, which is the same in EF Core and in the Dapper SQL, so case-insensitive matching and trailing-space handling are identical.",
    "The projection is returned as dynamic rows through connection.Query(sql, new { city }).ToList(), so the rows carry the column names CustomerId and Name, matching the anonymous type's members.",
    "The query class is named FindCustomersInCityQuery, because a class cannot share its name with the method it contains; the method itself is FindCustomersInCity, as required.",
    "The SQL is a C# 11 raw string literal, which the C# 14 build accepts; the {{schema}} placeholder is written inside the bracketed schema name in the SQL text.",
    "Dapper sends a null string parameter with the string type, so it arrives as nvarchar and compares with the nvarchar column without a conversion."
  ]
}
```