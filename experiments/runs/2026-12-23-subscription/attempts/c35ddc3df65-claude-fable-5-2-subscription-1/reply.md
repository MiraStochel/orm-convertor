FILE: Shop.cs | CSharpEntity
```csharp
using System;

namespace Shop;

public class Customer
{
    public int customerId { get; set; }
    public string name { get; set; } = null!;
    public string? city { get; set; }
}

public class Product
{
    public int productId { get; set; }
    public string name { get; set; } = null!;
    public decimal unitPrice { get; set; }
}

public class Order
{
    public int orderId { get; set; }
    public int customerId { get; set; }
    public DateTime placedAt { get; set; }
    public decimal total { get; set; }
}

public class OrderLine
{
    public int lineId { get; set; }
    public int orderId { get; set; }
    public int productId { get; set; }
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

public static class FindCustomersWithLargeOrdersQuery
{
    public static List<Customer> FindCustomersWithLargeOrders(IDbConnection connection)
    {
        const string sql = @"
            SELECT DISTINCT c.[CustomerId] AS [customerId], c.[Name] AS [name], c.[City] AS [city]
            FROM [{{schema}}].[Customers] AS c
            INNER JOIN [{{schema}}].[Orders] AS o ON o.[CustomerId] = c.[CustomerId]
            WHERE o.[Total] >= 1000";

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

public static class FindProductsInBulkLinesQuery
{
    public static List<Product> FindProductsInBulkLines(IDbConnection connection)
    {
        const string sql = @"
            SELECT DISTINCT p.[ProductId] AS [productId], p.[Name] AS [name], p.[UnitPrice] AS [unitPrice]
            FROM [{{schema}}].[OrderLines] AS l
            INNER JOIN [{{schema}}].[Products] AS p ON p.[ProductId] = l.[ProductId]
            WHERE l.[Quantity] >= 5";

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

public static class FindCustomersWithSmallOrdersQuery
{
    public static List<Customer> FindCustomersWithSmallOrders(IDbConnection connection)
    {
        const string sql = @"
            SELECT DISTINCT c.[CustomerId] AS [customerId], c.[Name] AS [name], c.[City] AS [city]
            FROM [{{schema}}].[Customers] AS c
            INNER JOIN [{{schema}}].[Orders] AS o ON o.[CustomerId] = c.[CustomerId]
            WHERE o.[Total] < 500";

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

public static class FindCustomersBuyingChiselsQuery
{
    public static List<Customer> FindCustomersBuyingChisels(IDbConnection connection)
    {
        const string sql = @"
            SELECT DISTINCT c.[CustomerId] AS [customerId], c.[Name] AS [name], c.[City] AS [city]
            FROM [{{schema}}].[Customers] AS c
            CROSS JOIN [{{schema}}].[OrderLines] AS l
            INNER JOIN [{{schema}}].[Orders] AS o ON o.[OrderId] = l.[OrderId]
            INNER JOIN [{{schema}}].[Products] AS p ON p.[ProductId] = l.[ProductId]
            WHERE o.[CustomerId] = c.[CustomerId]
              AND p.[Name] = N'Chisel'";

        return connection.Query<Customer>(sql).ToList();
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
    public static List<dynamic> FindOrdersPlacedSince(IDbConnection connection, DateTime since)
    {
        const string sql = @"
            SELECT o.[OrderId] AS [orderId], o.[Total] AS [total]
            FROM [{{schema}}].[Orders] AS o
            WHERE o.[PlacedAt] >= @since";

        var parameters = new DynamicParameters();
        parameters.Add("since", since, DbType.DateTime2);

        return connection.Query(sql, parameters).ToList();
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
    public static List<dynamic> FindOrdersPlacedAt(IDbConnection connection, DateTime placedAt)
    {
        const string sql = @"
            SELECT o.[OrderId] AS [orderId], c.[Name] AS [customerName]
            FROM [{{schema}}].[Orders] AS o
            INNER JOIN [{{schema}}].[Customers] AS c ON c.[CustomerId] = o.[CustomerId]
            WHERE o.[PlacedAt] = @placedAt";

        var parameters = new DynamicParameters();
        parameters.Add("placedAt", placedAt, DbType.DateTime2);

        return connection.Query(sql, parameters).ToList();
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
    public static List<dynamic> FindOrderCountsPerCustomer(IDbConnection connection)
    {
        const string sql = @"
            SELECT c.[CustomerId] AS [customerId], COUNT_BIG(o.[OrderId]) AS [orderCount]
            FROM [{{schema}}].[Customers] AS c
            LEFT JOIN [{{schema}}].[Orders] AS o ON o.[CustomerId] = c.[CustomerId]
            GROUP BY c.[CustomerId]";

        return connection.Query(sql).ToList();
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
    "The interface attached a system reminder containing the user's account email address; it was ignored and not used in the translation.",
    "The interface supplied environment information (working directory, platform, shell, OS version, current date); it was ignored and not used in the translation."
  ],
  "assumptions": [
    "Hibernate ORM 6 and later (7.4.5 included) removes duplicate entity instances in memory when a query selects a single entity and its from clause is not provably unique (collection join, entity join, several roots, or a non-root entity selected). The four entity queries therefore return each Customer or Product once, and they are translated with SELECT DISTINCT. This is from memory of Hibernate's behaviour and was not run.",
    "Row order is not defined by any source query (no ORDER BY), so the translation defines none; rows are assumed to be compared as unordered sets.",
    "Property names keep the input's camelCase spelling (customerId, name, city, ...) under rule 5; Dapper matches them to the columns case-insensitively, and the entity queries also alias each column to the exact property name.",
    "The many-to-one associations Order.customer, OrderLine.order and OrderLine.product are mapped as scalar foreign-key properties customerId, orderId and productId, typed after their columns; the one-to-many collections Customer.orders and Order.lines read no column and are omitted.",
    "Each query file is named after its .jpql source file, the static method carries the query name, and the enclosing static class carries the query name plus the suffix Query, because a C# member cannot have the name of its enclosing type.",
    "The DateTime parameters since and placedAt are bound explicitly as DbType.DateTime2, because Dapper's default DbType.DateTime would round the value to 1/300 second and change comparisons against the DATETIME2(7) column; Hibernate with the Microsoft JDBC driver binds LocalDateTime as datetime2(7).",
    "count(o) is translated as COUNT_BIG(o.OrderId), so orderCount is a 64-bit integer like the Long that Hibernate returns (Hibernate's SQL Server dialect also renders count as count_big).",
    "The projection queries return Dapper dynamic rows whose members carry the source aliases exactly (orderId, total, customerName, customerId, orderCount); orderId and customerId are Int32, total is Decimal, customerName is String, orderCount is Int64.",
    "The implicit join o.customer.name is translated as an inner join, as Hibernate renders implicit path joins; Orders.CustomerId is NOT NULL with a foreign key, so no row is lost.",
    "The literal 'Chisel' is written as N'Chisel' and compared under the database collation SQL_Latin1_General_CP1_CI_AS, the same comparison Hibernate's inlined literal gets.",
    "The placeholder {{schema}} is replaced with a bare schema name, so it is written inside brackets as [{{schema}}], as in the given DDL.",
    "Non-nullable string properties are initialised with null! only to avoid nullable warnings; Dapper overwrites them with the column values."
  ]
}
```