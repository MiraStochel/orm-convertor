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

FILE: Order.cs | CSharpEntity
```csharp
namespace Shop;

public class Order
{
    public int OrderId { get; set; }

    public decimal Total { get; set; }

    public Customer? Buyer { get; set; }

    public Customer Payer { get; set; } = null!;

}
```

FILE: FindCustomersInCityQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Shop;

public static class FindCustomersInCityQuery
{
public static List<dynamic> FindCustomersInCity(IDbConnection connection, string city)
{
    return connection.Query(
        """
        SELECT c.CustomerId AS CustomerId, c.Name AS Name
        FROM {{schema}}.Customers AS c
        WHERE c.City = @city
        """, new { city }).ToList();
}
}
```

FILE: SqlQuery.sql | SqlQuery
```sql
SELECT c.CustomerId AS CustomerId, c.Name AS Name
FROM {{schema}}.Customers AS c
WHERE c.City = @city
```

REPORT:
```json
{
  "model": "tool 2.5.1",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "database catalog: Unused"
  ],
  "assumptions": [
    "Loss (unit ShopContext.cs, artifact CSharp): The class 'ShopContext' is the EF Core context, not an entity; its DbSet properties and OnModelCreating are read as configuration (decision 132), and the class itself is not carried into the output.",
    "Loss (Address): [Owned] makes Address a value type of the entities holding it, not an entity; the intermediate representation carries only flat classes (excluded area 2), so the class is not translated and the properties typed by it leave with it (decision 177).",
    "Loss (Order.ShipTo): The type 'Address' of the property is a value type of the source, which the intermediate representation does not carry (excluded area 2); the property is left out of the entity (decision 177).",
    "Loss (Customer): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Customer): The source states SchemaName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Customer.Name): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Customer.City): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Customer.CustomerId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Customer.Name): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Customer.City): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Customer): The source states PrimaryKey and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Customer.CustomerId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Order): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Order): The source states SchemaName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Order.Total): The source states PrecisionAndScale and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Order.OrderId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Order.Total): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Order.Buyer): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Order.Payer): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Order): The source states PrimaryKey and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Order.OrderId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output."
  ]
}
```
