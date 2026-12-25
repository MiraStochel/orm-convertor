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
using Dapper;

namespace Shop;

public static class FindCustomersWithLargeOrdersQuery
{
    private const string Sql = """
        SELECT c.[CustomerId], c.[Name], c.[City]
        FROM [{{schema}}].[Customers] AS c
        INNER JOIN [{{schema}}].[Orders] AS o ON c.[CustomerId] = o.[CustomerId]
        WHERE o.[Total] >= 1000
        """;

    public static List<Customer> FindCustomersWithLargeOrders(IDbConnection connection)
    {
        return connection.Query<Customer>(Sql).AsList();
    }
}
```

FILE: FindProductsInBulkLines.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindProductsInBulkLinesQuery
{
    private const string Sql = """
        SELECT p.[ProductId], p.[Name], p.[UnitPrice]
        FROM [{{schema}}].[OrderLines] AS l
        INNER JOIN [{{schema}}].[Products] AS p ON p.[ProductId] = l.[ProductId]
        WHERE l.[Quantity] >= 5
        """;

    public static List<Product> FindProductsInBulkLines(IDbConnection connection)
    {
        return connection.Query<Product>(Sql).AsList();
    }
}
```

FILE: FindCustomersWithSmallOrders.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindCustomersWithSmallOrdersQuery
{
    private const string Sql = """
        SELECT c.[CustomerId], c.[Name], c.[City]
        FROM [{{schema}}].[Customers] AS c
        INNER JOIN [{{schema}}].[Orders] AS o ON o.[CustomerId] = c.[CustomerId]
        WHERE o.[Total] < 500
        """;

    public static List<Customer> FindCustomersWithSmallOrders(IDbConnection connection)
    {
        return connection.Query<Customer>(Sql).AsList();
    }
}
```

FILE: FindCustomersBuyingChisels.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindCustomersBuyingChiselsQuery
{
    private const string Sql = """
        SELECT c.[CustomerId], c.[Name], c.[City]
        FROM [{{schema}}].[Customers] AS c
        CROSS JOIN [{{schema}}].[OrderLines] AS l
        INNER JOIN [{{schema}}].[Orders] AS o ON o.[OrderId] = l.[OrderId]
        INNER JOIN [{{schema}}].[Products] AS p ON p.[ProductId] = l.[ProductId]
        WHERE o.[CustomerId] = c.[CustomerId]
          AND p.[Name] = N'Chisel'
        """;

    public static List<Customer> FindCustomersBuyingChisels(IDbConnection connection)
    {
        return connection.Query<Customer>(Sql).AsList();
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
        WHERE o.[PlacedAt] >= @since
        """;

    public static List<dynamic> FindOrdersPlacedSince(IDbConnection connection, DateTime since)
    {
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
        SELECT o.[OrderId] AS [orderId], c.[Name] AS [customerName]
        FROM [{{schema}}].[Orders] AS o
        INNER JOIN [{{schema}}].[Customers] AS c ON c.[CustomerId] = o.[CustomerId]
        WHERE o.[PlacedAt] = @placedAt
        """;

    public static List<dynamic> FindOrdersPlacedAt(IDbConnection connection, DateTime placedAt)
    {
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
    private const string Sql = """
        SELECT c.[CustomerId] AS [customerId], COUNT_BIG(o.[OrderId]) AS [orderCount]
        FROM [{{schema}}].[Customers] AS c
        LEFT JOIN [{{schema}}].[Orders] AS o ON c.[CustomerId] = o.[CustomerId]
        GROUP BY c.[CustomerId]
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
  "model": "Fable 5.2 (claude-fable-5-2)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "System prompt of the interface stating the agent identity (Claude Agent SDK) and the model name and ID; used only to fill the 'model' field of this report.",
    "Environment block supplied by the interface (working directory, platform, shell, OS version, current date, handling notes for downloaded files); ignored for the translation.",
    "Automatically attached account context containing the user's email address; ignored and not reproduced here."
  ],
  "assumptions": [
    "Each query file is named after its source query (FindX.cs) and holds one static class FindXQuery with one static method FindX. The class carries the suffix 'Query' because C# forbids a member with the same name as its enclosing type (CS0542).",
    "Entity properties are named and typed after the columns in PascalCase (CustomerId, Name, City, ...), which Dapper matches by column name. Many-to-one associations (Order.customer, OrderLine.order, OrderLine.product) became their foreign-key column properties (CustomerId, OrderId, ProductId). The one-to-many collections (Customer.orders, Order.lines) were dropped because they read no column.",
    "Hibernate 6/7 removes duplicate entities only for fetch joins. The four entity queries use plain joins, so they return one entity per joined SQL row; the translation therefore uses no DISTINCT, and a customer or product can appear several times.",
    "The source queries have no ORDER BY, so the translation adds none and row order is undefined on both sides. The SQL follows the join shape Hibernate generates, so that the plans are comparable.",
    "Implicit path joins in HQL (l.order.customer, l.product.name, o.customer.name) are inner joins and are translated as INNER JOIN.",
    "The DateTime parameters 'since' and 'placedAt' are bound through DynamicParameters with DbType.DateTime2. Dapper's default for DateTime is DbType.DateTime, which rounds to 1/300 s and would give wrong comparisons against the DATETIME2(7) column. Hibernate with the Microsoft JDBC driver binds LocalDateTime as datetime2. No global Dapper setting or type map is changed.",
    "count(o) is translated as COUNT_BIG(o.[OrderId]), so orderCount is a 64-bit integer (long), matching the Long that Hibernate returns for count; as far as I recall, Hibernate's SQL Server dialect also renders count as count_big.",
    "Projection queries return List<dynamic> of Dapper rows whose members carry exactly the source aliases: orderId, total, customerName, customerId, orderCount. Their values are int, decimal, string and long.",
    "The literal 'Chisel' is written as N'Chisel' because the column is NVARCHAR. The comparison runs in the database under the column collation, as in the source.",
    "Numeric literals of the source (1000, 500, 5) are inlined in the SQL as in the HQL, not turned into parameters.",
    "No commandTimeout is passed to Dapper; the 120-second timeout is taken to be part of the environment the caller supplies.",
    "The SQL texts are non-interpolated C# raw string literals, so the placeholder {{schema}} stands literally in the text (as [{{schema}}]) until the caller replaces it before compilation.",
    "Using directives for System, System.Collections.Generic and System.Linq are written explicitly where used, although the caller supplies them as implicit usings; the duplication produces only a hidden diagnostic.",
    "No tool was used and no web search or file access took place; the interface did not perform any by itself, as far as I can tell."
  ]
}
```