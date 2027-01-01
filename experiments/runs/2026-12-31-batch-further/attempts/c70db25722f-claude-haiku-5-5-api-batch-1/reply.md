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
FILE: FindOrderBuyers.query.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindOrderBuyersQuery
{
    public static List<dynamic> FindOrderBuyers(IDbConnection connection)
    {
        const string sql = @"
SELECT o.OrderId, b.Name AS BuyerName
FROM [{{schema}}].[Orders] AS o
LEFT JOIN [{{schema}}].[Customers] AS b ON b.CustomerId = o.BuyerCustomerId
ORDER BY o.OrderId;";

        return connection.Query<dynamic>(sql).ToList();
    }
}
```
FILE: FindOrdersPaidBy.query.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindOrdersPaidByQuery
{
    public static List<dynamic> FindOrdersPaidBy(IDbConnection connection, string? name)
    {
        const string sql = @"
SELECT o.OrderId, o.Total
FROM [{{schema}}].[Orders] AS o
INNER JOIN [{{schema}}].[Customers] AS p ON p.CustomerId = o.PayerCustomerId
WHERE p.Name = @name
ORDER BY o.OrderId;";

        return connection.Query<dynamic>(sql, new { name }).ToList();
    }
}
```
FILE: FindOrdersShippedTo.query.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindOrdersShippedToQuery
{
    public static List<dynamic> FindOrdersShippedTo(IDbConnection connection, string? city)
    {
        const string sql = @"
SELECT o.OrderId, o.ShipTo_Street AS Street
FROM [{{schema}}].[Orders] AS o
WHERE (o.ShipTo_City = @city OR (o.ShipTo_City IS NULL AND @city IS NULL))
ORDER BY o.OrderId;";

        return connection.Query<dynamic>(sql, new { city }).ToList();
    }
}
```
FILE: FindCustomerLabels.query.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindCustomerLabelsQuery
{
    public static List<dynamic> FindCustomerLabels(IDbConnection connection)
    {
        const string sql = @"
SELECT c.CustomerId,
       c.Name + N' (' + COALESCE(c.City, N'') + N')' AS Label
FROM [{{schema}}].[Customers] AS c
ORDER BY c.CustomerId;";

        return connection.Query<dynamic>(sql).ToList();
    }
}
```
REPORT:
```json
{
  "model": "Claude, a model by Anthropic (exact version not stated in my context)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "ShopContext.cs has no translation: the allowed roles are only CSharpEntity and CSharpQuery, and no repository, configuration or context class is permitted. The schema mapping is carried by the schema placeholder written into each SQL text.",
    "Customer.Label is not a column and is not mapped by EF Core, so it is not a property of the Customer entity. FindCustomerLabels computes it in SQL as Name + ' (' + COALESCE(City, '') + ')', which reproduces the C# concatenation (a null City gives an empty part, not a SQL NULL). This assumes EF Core evaluated Label on the client after loading the entity.",
    "FindOrderBuyers uses a LEFT JOIN to Customers through BuyerCustomerId, because Buyer is optional, so orders without a buyer are kept with BuyerName NULL.",
    "FindOrdersPaidBy uses an INNER JOIN to Customers through PayerCustomerId, because Payer is required.",
    "FindOrdersShippedTo compares ShipTo_City with a null-safe condition (equal, or both NULL when the parameter is null), which matches the EF Core null semantics for a comparison with a possibly null parameter. The projected column ShipTo_Street is aliased as Street, the member name the anonymous projection gives it.",
    "All three ORDER BY clauses order by OrderId. The source query has no ordering, so this is an addition that makes the row order deterministic; it does not change the set of rows.",
    "The result rows are DapperRow objects obtained through Query<dynamic>, returned as List<dynamic>. Each query method has a static class named with the suffix Query (for example FindOrderBuyersQuery) because a member cannot share the name of its enclosing type.",
    "The string parameters are typed string? so that a null argument is accepted and yields the same rows as the EF Core query for a null value.",
    "The entity classes Customer, Order and Address mirror the table columns. Order holds the owned ShipTo columns flat as ShipTo_Street and ShipTo_City, since Dapper does not map nested objects. Buyer and Payer navigations are not mapped. Address is kept as a plain class for the owned type and is not used by the queries."
  ]
}
```