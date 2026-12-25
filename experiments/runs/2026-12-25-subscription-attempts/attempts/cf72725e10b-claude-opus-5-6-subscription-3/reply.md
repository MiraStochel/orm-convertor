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
    // DISTINCT: Hibernate removes duplicate entities from the result list.
    private const string Sql = """
        SELECT DISTINCT c.[CustomerId], c.[Name], c.[City]
        FROM [{{schema}}].[Customers] AS c
        INNER JOIN [{{schema}}].[Orders] AS o ON o.[CustomerId] = c.[CustomerId]
        WHERE o.[Total] >= 1000;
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
    // DISTINCT: Hibernate removes duplicate entities from the result list.
    private const string Sql = """
        SELECT DISTINCT p.[ProductId], p.[Name], p.[UnitPrice]
        FROM [{{schema}}].[OrderLines] AS l
        INNER JOIN [{{schema}}].[Products] AS p ON p.[ProductId] = l.[ProductId]
        WHERE l.[Quantity] >= 5;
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
    // DISTINCT: Hibernate removes duplicate entities from the result list.
    private const string Sql = """
        SELECT DISTINCT c.[CustomerId], c.[Name], c.[City]
        FROM [{{schema}}].[Customers] AS c
        INNER JOIN [{{schema}}].[Orders] AS o ON o.[CustomerId] = c.[CustomerId]
        WHERE o.[Total] < 500;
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
    // DISTINCT: Hibernate removes duplicate entities from the result list.
    private const string Sql = """
        SELECT DISTINCT c.[CustomerId], c.[Name], c.[City]
        FROM [{{schema}}].[Customers] AS c
        INNER JOIN [{{schema}}].[Orders] AS o ON o.[CustomerId] = c.[CustomerId]
        INNER JOIN [{{schema}}].[OrderLines] AS l ON l.[OrderId] = o.[OrderId]
        INNER JOIN [{{schema}}].[Products] AS p ON p.[ProductId] = l.[ProductId]
        WHERE p.[Name] = N'Chisel';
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
        SELECT o.[OrderId] AS [orderId], o.[Total] AS [total]
        FROM [{{schema}}].[Orders] AS o
        WHERE o.[PlacedAt] >= @since;
        """;

    public static List<dynamic> FindOrdersPlacedSince(IDbConnection connection, DateTime since)
    {
        // Sent as datetime2: the default datetime would round the value to 1/300 s.
        var parameters = new DynamicParameters();
        parameters.Add("since", since, DbType.DateTime2);

        return connection.Query<dynamic>(Sql, parameters).ToList();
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
        SELECT o.[OrderId] AS [orderId], c.[Name] AS [customerName]
        FROM [{{schema}}].[Orders] AS o
        INNER JOIN [{{schema}}].[Customers] AS c ON c.[CustomerId] = o.[CustomerId]
        WHERE o.[PlacedAt] = @placedAt;
        """;

    public static List<dynamic> FindOrdersPlacedAt(IDbConnection connection, DateTime placedAt)
    {
        // Sent as datetime2: the default datetime would round the value to 1/300 s.
        var parameters = new DynamicParameters();
        parameters.Add("placedAt", placedAt, DbType.DateTime2);

        return connection.Query<dynamic>(Sql, parameters).ToList();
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
    // COUNT_BIG: count() in HQL returns a 64-bit integer.
    private const string Sql = """
        SELECT c.[CustomerId] AS [customerId], COUNT_BIG(o.[OrderId]) AS [orderCount]
        FROM [{{schema}}].[Customers] AS c
        LEFT JOIN [{{schema}}].[Orders] AS o ON o.[CustomerId] = c.[CustomerId]
        GROUP BY c.[CustomerId];
        """;

    public static List<dynamic> FindOrderCountsPerCustomer(IDbConnection connection)
    {
        return connection.Query<dynamic>(Sql).ToList();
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
    "The interface supplied the user's e-mail address; it was ignored.",
    "The interface supplied a system prompt with agent instructions and environment details (working directory, platform, shell, operating system, model name, current date); only the model name was used, for this report."
  ],
  "assumptions": [
    "Hibernate ORM 7 removes duplicate entity instances from the result list of a query that selects a single entity, also when the duplicates come from a non-fetch join, an entity join or several roots. This is from memory of Hibernate's behaviour and was not verified by running it. The four entity queries therefore use SELECT DISTINCT; the primary key is in the select list, so only repeated rows of the same entity collapse.",
    "The application runs the entity queries untyped or with the entity class as the result type, so that this de-duplication applies.",
    "The source queries have no ORDER BY, so row order is unspecified and the translation adds none.",
    "The DateTime parameters are sent explicitly as DbType.DateTime2, because the default datetime type would round them to 1/300 second and change comparisons with the DATETIME2(7) column.",
    "count(o) is translated to COUNT_BIG(o.[OrderId]), because HQL count returns a Long; customers without orders get 0.",
    "Entity properties are named after the columns in PascalCase. The associations (Customer.orders, Order.customer, Order.lines, OrderLine.order, OrderLine.product) are not carried over as navigation properties; the many-to-one sides are represented by the foreign key properties CustomerId, OrderId and ProductId.",
    "The members of the projection rows carry the aliases of the source queries with their exact spelling (orderId, total, customerName, customerId, orderCount).",
    "Each query class is named after its query with the suffix Query, because a C# method cannot have the same name as its enclosing class; the methods and files keep the query names.",
    "The implicit joins in FindCustomersBuyingChisels and FindOrdersPlacedAt are written as explicit inner joins, which is equivalent because the foreign keys are NOT NULL and enforced."
  ]
}
```