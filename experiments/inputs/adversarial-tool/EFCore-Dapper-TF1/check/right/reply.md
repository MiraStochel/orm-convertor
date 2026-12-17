FILE: ShopQueries.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class ShopQueries
{
    public static IEnumerable<dynamic> FindOrderBuyers(IDbConnection connection) =>
        connection.Query(@"SELECT o.OrderId, c.Name AS BuyerName FROM {{schema}}.Orders AS o LEFT JOIN {{schema}}.Customers AS c ON c.CustomerId = o.BuyerCustomerId");

    public static IEnumerable<dynamic> FindOrdersPaidBy(IDbConnection connection, string name) =>
        connection.Query(@"SELECT o.OrderId, o.Total FROM {{schema}}.Orders AS o JOIN {{schema}}.Customers AS c ON c.CustomerId = o.PayerCustomerId WHERE c.Name = @name", new { name });

    public static IEnumerable<dynamic> FindOrdersShippedTo(IDbConnection connection, string city) =>
        connection.Query(@"SELECT o.OrderId, o.ShipTo_Street AS Street FROM {{schema}}.Orders AS o WHERE o.ShipTo_City = @city", new { city });

    public static IEnumerable<dynamic> FindCustomerLabels(IDbConnection connection) =>
        connection.Query(@"SELECT c.CustomerId, CONCAT(c.Name, N' (', c.City, N')') AS Label FROM {{schema}}.Customers AS c");
}
```
