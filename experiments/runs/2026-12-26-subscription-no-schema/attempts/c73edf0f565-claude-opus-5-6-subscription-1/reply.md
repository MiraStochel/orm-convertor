FILE: Customer.cs | CSharpEntity
```csharp
namespace Shop;

public class Customer
{
    public int CustomerId { get; set; }

    public string Name { get; set; } = string.Empty;

    public string? City { get; set; }
}
```

FILE: Product.cs | CSharpEntity
```csharp
namespace Shop;

public class Product
{
    public int ProductId { get; set; }

    public string Name { get; set; } = string.Empty;

    public decimal UnitPrice { get; set; }
}
```

FILE: Order.cs | CSharpEntity
```csharp
using System;

namespace Shop;

public class Order
{
    public int OrderId { get; set; }

    public int CustomerId { get; set; }

    public DateTime PlacedAt { get; set; }

    public decimal Total { get; set; }
}
```

FILE: OrderLine.cs | CSharpEntity
```csharp
namespace Shop;

public class OrderLine
{
    public int LineId { get; set; }

    public int OrderId { get; set; }

    public int ProductId { get; set; }

    public int Quantity { get; set; }
}
```

FILE: FindCustomersWithLargeOrders.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindCustomersWithLargeOrdersQuery
{
    // Hibernate returns each selected entity once, however many orders match.
    private const string Sql = """
        SELECT c.CustomerId, c.Name, c.City
        FROM {{schema}}.Customers AS c
        WHERE EXISTS (
            SELECT 1
            FROM {{schema}}.Orders AS o
            WHERE o.CustomerId = c.CustomerId
              AND o.Total >= 1000
        )
        """;

    public static List<Customer> FindCustomersWithLargeOrders(IDbConnection connection)
    {
        return connection.Query<Customer>(Sql).ToList();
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

public static class FindProductsInBulkLinesQuery
{
    // Hibernate returns each selected entity once, however many lines match.
    private const string Sql = """
        SELECT p.ProductId, p.Name, p.UnitPrice
        FROM {{schema}}.Products AS p
        WHERE EXISTS (
            SELECT 1
            FROM {{schema}}.OrderLines AS l
            WHERE l.ProductId = p.ProductId
              AND l.Quantity >= 5
        )
        """;

    public static List<Product> FindProductsInBulkLines(IDbConnection connection)
    {
        return connection.Query<Product>(Sql).ToList();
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

public static class FindCustomersWithSmallOrdersQuery
{
    // Hibernate returns each selected entity once, however many orders match.
    private const string Sql = """
        SELECT c.CustomerId, c.Name, c.City
        FROM {{schema}}.Customers AS c
        WHERE EXISTS (
            SELECT 1
            FROM {{schema}}.Orders AS o
            WHERE o.CustomerId = c.CustomerId
              AND o.Total < 500
        )
        """;

    public static List<Customer> FindCustomersWithSmallOrders(IDbConnection connection)
    {
        return connection.Query<Customer>(Sql).ToList();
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

public static class FindCustomersBuyingChiselsQuery
{
    // Hibernate returns each selected entity once, however many lines match.
    private const string Sql = """
        SELECT c.CustomerId, c.Name, c.City
        FROM {{schema}}.Customers AS c
        WHERE EXISTS (
            SELECT 1
            FROM {{schema}}.OrderLines AS l
            INNER JOIN {{schema}}.Orders AS o ON o.OrderId = l.OrderId
            INNER JOIN {{schema}}.Products AS p ON p.ProductId = l.ProductId
            WHERE o.CustomerId = c.CustomerId
              AND p.Name = 'Chisel'
        )
        """;

    public static List<Customer> FindCustomersBuyingChisels(IDbConnection connection)
    {
        return connection.Query<Customer>(Sql).ToList();
    }
}
```

FILE: FindOrdersPlacedSince.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindOrdersPlacedSinceQuery
{
    private const string Sql = """
        SELECT o.OrderId AS orderId, o.Total AS total
        FROM {{schema}}.Orders AS o
        WHERE o.PlacedAt >= @since
        """;

    public static List<dynamic> FindOrdersPlacedSince(IDbConnection connection, DateTime since)
    {
        // Sent as datetime2: the default, datetime, would round the value to 1/300 second.
        var parameters = new DynamicParameters();
        parameters.Add("since", since, DbType.DateTime2);

        return connection.Query(Sql, parameters).ToList();
    }
}
```

FILE: FindOrdersPlacedAt.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindOrdersPlacedAtQuery
{
    private const string Sql = """
        SELECT o.OrderId AS orderId, c.Name AS customerName
        FROM {{schema}}.Orders AS o
        INNER JOIN {{schema}}.Customers AS c ON c.CustomerId = o.CustomerId
        WHERE o.PlacedAt = @placedAt
        """;

    public static List<dynamic> FindOrdersPlacedAt(IDbConnection connection, DateTime placedAt)
    {
        // Sent as datetime2: the default, datetime, would round the value to 1/300 second.
        var parameters = new DynamicParameters();
        parameters.Add("placedAt", placedAt, DbType.DateTime2);

        return connection.Query(Sql, parameters).ToList();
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

public static class FindOrderCountsPerCustomerQuery
{
    // COUNT_BIG yields a long, as count() does in HQL.
    private const string Sql = """
        SELECT c.CustomerId AS customerId, COUNT_BIG(o.OrderId) AS orderCount
        FROM {{schema}}.Customers AS c
        LEFT JOIN {{schema}}.Orders AS o ON o.CustomerId = c.CustomerId
        GROUP BY c.CustomerId
        """;

    public static List<dynamic> FindOrderCountsPerCustomer(IDbConnection connection)
    {
        return connection.Query(Sql).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system reminder inserted by the interface with the user's email address; ignored in the translation",
    "A system prompt of the interface: agent identity and model name, a note on writing speed and time estimates, and environment details (working directory, platform, shell, OS version, handling of downloaded files, current date); only the model name was used, for this report"
  ],
  "assumptions": [
    "Hibernate ORM 7 removes duplicate entity instances from the result list of a query that selects a single entity and whose joins or multiple roots can multiply rows, even without 'distinct'. The four entity queries therefore return each customer or product once, written with EXISTS. This rests on knowledge of Hibernate's behaviour and was not verified by running it.",
    "No source query has an ORDER BY, so the row order is taken as unspecified and none was added.",
    "The entity classes contain only properties that read a column. The associations Order.customer, OrderLine.order and OrderLine.product are represented by their foreign key columns CustomerId, OrderId and ProductId; the collections Customer.orders and Order.lines are omitted because they read no column and no query returns them.",
    "Property names are the Java names in PascalCase, which are also the column names; the projection members keep the exact aliases of the source queries (orderId, total, customerName, customerId, orderCount).",
    "The DateTime parameters are sent explicitly as DbType.DateTime2, because the default datetime type would round them and change comparisons with the datetime2(7) column PlacedAt.",
    "count(o) is translated as COUNT_BIG(o.OrderId), so that orderCount is a 64-bit integer as in Hibernate and customers without orders get 0.",
    "City is a nullable string because its mapping does not declare nullable = false; all other columns are treated as not nullable.",
    "Each query class is named after its query with the suffix Query, because a C# method cannot have the name of its enclosing class; the method and the file keep the name of the source query.",
    "The value that replaces {{schema}} is a regular SQL identifier that needs no brackets."
  ]
}
```