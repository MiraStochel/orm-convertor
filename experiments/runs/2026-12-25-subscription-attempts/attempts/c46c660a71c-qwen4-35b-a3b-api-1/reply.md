FILE: Shop.cs | CSharpEntity

```csharp
namespace Shop;

// Mapped to {{schema}}.[Customers]
//   CustomerId -> [CustomerId] (int, PK)
//   Name       -> [Name]       (nvarchar(100))
//   City       -> [City]       (nvarchar(50), nullable)
public class Customer
{
    public int CustomerId { get; set; }

    public string Name { get; set; } = null!;

    public string? City { get; set; }

    // Computed, not a column: it is never read from the database.
    public string Label => Name + " (" + City + ")";
}

// Owned type: in {{schema}}.[Orders] its properties are stored as the
// prefixed columns [ShipTo_Street] (nvarchar(100), nullable) and
// [ShipTo_City] (nvarchar(50), nullable).
public class Address
{
    public string? Street { get; set; }

    public string? City { get; set; }
}

// Mapped to {{schema}}.[Orders]
//   OrderId -> [OrderId]          (int, PK)
//   Total   -> [Total]            (decimal(10,2))
//   Buyer   -> [BuyerCustomerId]  (int, nullable, FK to {{schema}}.[Customers].[CustomerId])
//   Payer   -> [PayerCustomerId]  (int, FK to {{schema}}.[Customers].[CustomerId])
//   ShipTo  -> [ShipTo_Street], [ShipTo_City]
public class Order
{
    public int OrderId { get; set; }

    public decimal Total { get; set; }

    public Customer? Buyer { get; set; }

    public Customer Payer { get; set; } = null!;

    public Address ShipTo { get; set; } = null!;
}
```

FILE: FindCustomersInCity.query.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindCustomersInCity
{
    // SELECT c.CustomerId, c.Name FROM {{schema}}.[Customers] AS c WHERE c.City = @city
    public static List<dynamic> FindCustomersInCity(IDbConnection connection, string city)
    {
        const string sql = @"SELECT [c].[CustomerId] AS [CustomerId], [c].[Name] AS [Name]
FROM {{schema}}.[Customers] AS [c]
WHERE [c].[City] = @city";

        return connection.Query<dynamic>(sql, new { city }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic) - assistant answering from the prompt alone",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The free variable 'city' of FindCustomersInCity is a string, matching the nullable nvarchar(50) column Customers.City; the method takes it as a non-nullable 'string' parameter and passes it as the single Dapper parameter @city.",
    "The source query projects an anonymous type (CustomerId, Name), so the translated method returns List<dynamic>: Dapper materialises each row as a DapperRow whose members are named CustomerId and Name, exactly like the source projection's members.",
    "The SQL text is hand-written T-SQL against {{schema}}.[Customers] with no join, since the source query reads only Customers; a NULL @city yields no rows with '= @city', the same result EF Core's equality produces.",
    "No EF Core attributes are emitted (only Dapper and its dependencies are referenced); the table and column mapping is expressed in the SQL text and documented in comments on the entity classes. The entity classes keep the shape of the input, including the read-only computed 'Label' (never a column, so Dapper never reads it) and the navigation/owned properties Buyer, Payer and ShipTo, which no query in the input uses.",
    "The entity classes are all placed in one file Shop.cs in the file-scoped namespace Shop;, as the input does; ShopContext.cs is not translated because Dapper needs no context class.",
    "The files include explicit 'using System.Collections.Generic;' and 'using System.Linq;' usage via implicit usings; 'using System.Collections.Generic;' is written out explicitly and 'ToList()' relies on the caller's implicit 'using System.Linq;'.",
    "No search, network access, repository browsing, code execution or file reading/writing was performed; nothing outside this message was used."
  ]
}
```