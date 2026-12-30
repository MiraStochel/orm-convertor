FILE: Customer.cs | CSharpEntity
```csharp
namespace Shop;

public class Customer
{
    public int customerId { get; set; }

    public string name { get; set; } = null!;

    public string? city { get; set; }
}
```
FILE: Product.cs | CSharpEntity
```csharp
namespace Shop;

public class Product
{
    public int productId { get; set; }

    public string name { get; set; } = null!;

    public decimal unitPrice { get; set; }
}
```
FILE: Order.cs | CSharpEntity
```csharp
using System;

namespace Shop;

public class Order
{
    public int orderId { get; set; }

    public Customer? customer { get; set; }

    public DateTime placedAt { get; set; }

    public decimal total { get; set; }
}
```
FILE: OrderLine.cs | CSharpEntity
```csharp
namespace Shop;

public class OrderLine
{
    public int lineId { get; set; }

    public Order? order { get; set; }

    public Product? product { get; set; }

    public int quantity { get; set; }
}
```
FILE: FindCustomersWithLargeOrders.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindCustomersWithLargeOrdersQuery
{
    public static List<Customer> FindCustomersWithLargeOrders(IDbConnection connection)
    {
        const string sql = @"SELECT DISTINCT c.CustomerId AS customerId, c.Name AS name, c.City AS city
FROM {{schema}}.Customers c
JOIN {{schema}}.Orders o ON o.CustomerId = c.CustomerId
WHERE o.Total >= 1000";
        return connection.Query<Customer>(sql).ToList();
    }
}
```
FILE: FindProductsInBulkLines.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindProductsInBulkLinesQuery
{
    public static List<Product> FindProductsInBulkLines(IDbConnection connection)
    {
        const string sql = @"SELECT DISTINCT p.ProductId AS productId, p.Name AS name, p.UnitPrice AS unitPrice
FROM {{schema}}.OrderLines l
JOIN {{schema}}.Products p ON p.ProductId = l.ProductId
WHERE l.Quantity >= 5";
        return connection.Query<Product>(sql).ToList();
    }
}
```
FILE: FindCustomersWithSmallOrders.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindCustomersWithSmallOrdersQuery
{
    public static List<Customer> FindCustomersWithSmallOrders(IDbConnection connection)
    {
        const string sql = @"SELECT DISTINCT c.CustomerId AS customerId, c.Name AS name, c.City AS city
FROM {{schema}}.Customers c
JOIN {{schema}}.Orders o ON o.CustomerId = c.CustomerId
WHERE o.Total < 500";
        return connection.Query<Customer>(sql).ToList();
    }
}
```
FILE: FindCustomersBuyingChisels.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindCustomersBuyingChiselsQuery
{
    public static List<Customer> FindCustomersBuyingChisels(IDbConnection connection)
    {
        const string sql = @"SELECT DISTINCT c.CustomerId AS customerId, c.Name AS name, c.City AS city
FROM {{schema}}.Customers c, {{schema}}.OrderLines l, {{schema}}.Orders o, {{schema}}.Products p
WHERE l.OrderId = o.OrderId
  AND o.CustomerId = c.CustomerId
  AND l.ProductId = p.ProductId
  AND p.Name = 'Chisel'";
        return connection.Query<Customer>(sql).ToList();
    }
}
```
FILE: FindOrdersPlacedSince.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindOrdersPlacedSinceQuery
{
    public static List<dynamic> FindOrdersPlacedSince(IDbConnection connection, DateTime since)
    {
        const string sql = @"SELECT o.OrderId AS orderId, o.Total AS total
FROM {{schema}}.Orders o
WHERE o.PlacedAt >= @since";
        var parameters = new DynamicParameters();
        parameters.Add("since", since, DbType.DateTime2);
        return connection.Query<dynamic>(sql, parameters).ToList();
    }
}
```
FILE: FindOrdersPlacedAt.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindOrdersPlacedAtQuery
{
    public static List<dynamic> FindOrdersPlacedAt(IDbConnection connection, DateTime placedAt)
    {
        const string sql = @"SELECT o.OrderId AS orderId, c.Name AS customerName
FROM {{schema}}.Orders o
JOIN {{schema}}.Customers c ON c.CustomerId = o.CustomerId
WHERE o.PlacedAt = @placedAt";
        var parameters = new DynamicParameters();
        parameters.Add("placedAt", placedAt, DbType.DateTime2);
        return connection.Query<dynamic>(sql, parameters).ToList();
    }
}
```
FILE: FindOrderCountsPerCustomer.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindOrderCountsPerCustomerQuery
{
    public static List<dynamic> FindOrderCountsPerCustomer(IDbConnection connection)
    {
        const string sql = @"SELECT c.CustomerId AS customerId, CAST(COUNT(o.OrderId) AS BIGINT) AS orderCount
FROM {{schema}}.Customers c
LEFT JOIN {{schema}}.Orders o ON o.CustomerId = c.CustomerId
GROUP BY c.CustomerId";
        return connection.Query<dynamic>(sql).ToList();
    }
}
```
REPORT:
```json
{
  "model": "Qwen3.6",
  "toolsUsed": ["check", "search_documentation"],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity classes keep the Java scalar property names (customerId, name, city, productId, unitPrice, ...) and drop the association properties (orders, customer, lines, order, product), which have no columns and are not needed by any query; each entity query aliases its columns to exactly those property names, so Dapper maps the rows whatever its column-name case-sensitivity behaviour.",
    "The DateTime parameters since and placedAt are sent via DynamicParameters with DbType.DateTime2: Dapper's default DateTime binding uses the lower-precision SQL Server datetime type, which rounds values against the DATETIME2(7) columns and changed the matched rows; the check confirmed this fixed both parameterised queries.",
    "The four entity-select queries use SELECT DISTINCT: the check showed the source results compare as one row per selected entity (two queries agreed only after adding DISTINCT), while a plain join would repeat an entity once per matching join row.",
    "count(o) over the left join is translated to CAST(COUNT(o.OrderId) AS BIGINT), since OrderId is NOT NULL and Hibernate's count() yields a Long.",
    "FindCustomersBuyingChisels keeps the implicit cross-join form of the HQL (FROM Customers c, OrderLines l, Orders o, Products p with the join conditions in the WHERE clause), which is semantically the same as the inner joins it implies.",
    "Each query file holds one public static class named <QueryName>Query with one public static method named exactly after the query; projection queries return List<dynamic> whose DapperRow members carry the source aliases (orderId, total, customerName, customerId, orderCount).",
    "The final answer was reached after the last permitted tool call; in the final round DISTINCT was added to the two remaining entity queries on the basis of the verified result for the first two, without being re-checked."
  ]
}
```