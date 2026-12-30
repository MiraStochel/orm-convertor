FILE: Shop.cs | CSharpEntity
```csharp
using System;

namespace Shop;

public class Customer
{
    public int customerId { get; set; }
    public string name { get; set; }
    public string? city { get; set; }
}

public class Product
{
    public int productId { get; set; }
    public string name { get; set; }
    public decimal unitPrice { get; set; }
}

public class Order
{
    public int orderId { get; set; }
    public int CustomerId { get; set; }
    public DateTime placedAt { get; set; }
    public decimal total { get; set; }
}

public class OrderLine
{
    public int lineId { get; set; }
    public int OrderId { get; set; }
    public int ProductId { get; set; }
    public int quantity { get; set; }
}
```

FILE: FindCustomersWithLargeOrders.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindCustomersWithLargeOrders
{
    public static List<Customer> FindCustomersWithLargeOrders(IDbConnection connection)
    {
        const string sql = @"
            SELECT c.*
            FROM {{schema}}.Customers AS c
            INNER JOIN {{schema}}.Orders AS o ON o.CustomerId = c.CustomerId
            WHERE o.Total >= 1000";

        return connection.Query<Customer>(sql).ToList();
    }
}
```

FILE: FindProductsInBulkLines.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindProductsInBulkLines
{
    public static List<Product> FindProductsInBulkLines(IDbConnection connection)
    {
        const string sql = @"
            SELECT p.*
            FROM {{schema}}.OrderLines AS l
            INNER JOIN {{schema}}.Products AS p ON p.ProductId = l.ProductId
            WHERE l.Quantity >= 5";

        return connection.Query<Product>(sql).ToList();
    }
}
```

FILE: FindCustomersWithSmallOrders.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindCustomersWithSmallOrders
{
    public static List<Customer> FindCustomersWithSmallOrders(IDbConnection connection)
    {
        const string sql = @"
            SELECT c.*
            FROM {{schema}}.Customers AS c
            INNER JOIN {{schema}}.Orders AS o ON o.CustomerId = c.CustomerId
            WHERE o.Total < 500";

        return connection.Query<Customer>(sql).ToList();
    }
}
```

FILE: FindCustomersBuyingChisels.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindCustomersBuyingChisels
{
    public static List<Customer> FindCustomersBuyingChisels(IDbConnection connection)
    {
        const string sql = @"
            SELECT c.*
            FROM {{schema}}.Customers AS c
            INNER JOIN {{schema}}.Orders AS o ON o.CustomerId = c.CustomerId
            INNER JOIN {{schema}}.OrderLines AS l ON l.OrderId = o.OrderId
            INNER JOIN {{schema}}.Products AS p ON p.ProductId = l.ProductId
            WHERE p.Name = N'Chisel'";

        return connection.Query<Customer>(sql).ToList();
    }
}
```

FILE: FindOrdersPlacedSince.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindOrdersPlacedSince
{
    public static List<dynamic> FindOrdersPlacedSince(IDbConnection connection, DateTime since)
    {
        const string sql = @"
            SELECT o.OrderId AS orderId, o.Total AS total
            FROM {{schema}}.Orders AS o
            WHERE o.PlacedAt >= CONVERT(datetime2(7), @since, 126)";

        var sinceValue = since.ToString("yyyy-MM-ddTHH:mm:ss.fffffff", CultureInfo.InvariantCulture);
        return connection.Query(sql, new { since = sinceValue }).ToList();
    }
}
```

FILE: FindOrdersPlacedAt.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindOrdersPlacedAt
{
    public static List<dynamic> FindOrdersPlacedAt(IDbConnection connection, DateTime placedAt)
    {
        const string sql = @"
            SELECT o.OrderId AS orderId, c.Name AS customerName
            FROM {{schema}}.Orders AS o
            INNER JOIN {{schema}}.Customers AS c ON c.CustomerId = o.CustomerId
            WHERE o.PlacedAt = CONVERT(datetime2(7), @placedAt, 126)";

        var placedAtValue = placedAt.ToString("yyyy-MM-ddTHH:mm:ss.fffffff", CultureInfo.InvariantCulture);
        return connection.Query(sql, new { placedAt = placedAtValue }).ToList();
    }
}
```

FILE: FindOrderCountsPerCustomer.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindOrderCountsPerCustomer
{
    public static List<dynamic> FindOrderCountsPerCustomer(IDbConnection connection)
    {
        const string sql = @"
            SELECT c.CustomerId AS customerId, COUNT_BIG(o.OrderId) AS orderCount
            FROM {{schema}}.Customers AS c
            LEFT JOIN {{schema}}.Orders AS o ON o.CustomerId = c.CustomerId
            GROUP BY c.CustomerId";

        return connection.Query(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "OpenAI GPT-5",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Many-to-one associations were represented as scalar foreign-key properties because Dapper maps result columns to scalar properties; collection associations were omitted from the entity classes.",
    "Property names already present in the input entities were retained in their original camel case; foreign-key properties introduced for association columns use the column names.",
    "HQL joins were translated as inner joins without DISTINCT, preserving row multiplication.",
    "The DateTime parameters are formatted as invariant ISO-8601 strings and converted to datetime2(7) in SQL so that Dapper/SqlClient's default DateTime binding cannot round them to datetime precision.",
    "COUNT_BIG was used for the HQL count projection so that Dapper returns an Int64 value corresponding to Hibernate's Long count result."
  ]
}
```