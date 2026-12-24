FILE: Customer.cs | CSharpEntity
```csharp
namespace Shop;

public class Customer
{
    public int customerId { get; set; }

    public string name { get; set; }

    public string? city { get; set; }

    public List<Order> orders { get; set; }

}
```

FILE: Product.cs | CSharpEntity
```csharp
namespace Shop;

public class Product
{
    public int productId { get; set; }

    public string name { get; set; }

    public decimal unitPrice { get; set; }

}
```

FILE: Order.cs | CSharpEntity
```csharp
namespace Shop;

public class Order
{
    public int orderId { get; set; }

    public Customer customer { get; set; }

    public DateTime placedAt { get; set; }

    public decimal total { get; set; }

    public List<OrderLine> lines { get; set; }

}
```

FILE: OrderLine.cs | CSharpEntity
```csharp
namespace Shop;

public class OrderLine
{
    public int lineId { get; set; }

    public Order order { get; set; }

    public Product product { get; set; }

    public int quantity { get; set; }

}
```

FILE: FindCustomersWithLargeOrdersQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Shop;

public static class FindCustomersWithLargeOrdersQuery
{
public static List<Customer> FindCustomersWithLargeOrders(IDbConnection connection)
{
    return connection.Query<Customer>(
        """
        SELECT DISTINCT c.*
        FROM {{schema}}.Customers AS c
        INNER JOIN {{schema}}.Orders o ON o.CustomerId = c.CustomerId
        WHERE o.Total >= 1000
        """).ToList();
}
}
```

FILE: SqlQuery.sql | SqlQuery
```sql
SELECT DISTINCT c.*
FROM {{schema}}.Customers AS c
INNER JOIN {{schema}}.Orders o ON o.CustomerId = c.CustomerId
WHERE o.Total >= 1000
```

FILE: FindProductsInBulkLinesQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Shop;

public static class FindProductsInBulkLinesQuery
{
public static List<Product> FindProductsInBulkLines(IDbConnection connection)
{
    return connection.Query<Product>(
        """
        SELECT DISTINCT p.*
        FROM {{schema}}.OrderLines AS l
        INNER JOIN {{schema}}.Products p ON l.ProductId = p.ProductId
        WHERE l.Quantity >= 5
        """).ToList();
}
}
```

FILE: SqlQuery2.sql | SqlQuery
```sql
SELECT DISTINCT p.*
FROM {{schema}}.OrderLines AS l
INNER JOIN {{schema}}.Products p ON l.ProductId = p.ProductId
WHERE l.Quantity >= 5
```

FILE: FindCustomersWithSmallOrdersQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Shop;

public static class FindCustomersWithSmallOrdersQuery
{
public static List<Customer> FindCustomersWithSmallOrders(IDbConnection connection)
{
    return connection.Query<Customer>(
        """
        SELECT DISTINCT c.*
        FROM {{schema}}.Customers AS c
        INNER JOIN {{schema}}.Orders o ON o.CustomerId = c.CustomerId
        WHERE o.Total < 500
        """).ToList();
}
}
```

FILE: SqlQuery3.sql | SqlQuery
```sql
SELECT DISTINCT c.*
FROM {{schema}}.Customers AS c
INNER JOIN {{schema}}.Orders o ON o.CustomerId = c.CustomerId
WHERE o.Total < 500
```

FILE: FindCustomersBuyingChiselsQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Shop;

public static class FindCustomersBuyingChiselsQuery
{
public static List<Customer> FindCustomersBuyingChisels(IDbConnection connection)
{
    return connection.Query<Customer>(
        """
        SELECT DISTINCT c.*
        FROM {{schema}}.Customers AS c
        CROSS JOIN {{schema}}.OrderLines l
        INNER JOIN {{schema}}.Orders l_order ON l.OrderId = l_order.OrderId
        INNER JOIN {{schema}}.Products l_product ON l.ProductId = l_product.ProductId
        WHERE l_order.CustomerId = c.CustomerId AND l_product.Name = 'Chisel'
        """).ToList();
}
}
```

FILE: SqlQuery4.sql | SqlQuery
```sql
SELECT DISTINCT c.*
FROM {{schema}}.Customers AS c
CROSS JOIN {{schema}}.OrderLines l
INNER JOIN {{schema}}.Orders l_order ON l.OrderId = l_order.OrderId
INNER JOIN {{schema}}.Products l_product ON l.ProductId = l_product.ProductId
WHERE l_order.CustomerId = c.CustomerId AND l_product.Name = 'Chisel'
```

FILE: FindOrdersPlacedSinceQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Shop;

public static class FindOrdersPlacedSinceQuery
{
public static List<dynamic> FindOrdersPlacedSince(IDbConnection connection, DateTime since)
{
    var parameters = new DynamicParameters();
        parameters.Add("since", since, DbType.DateTime2);
        return connection.Query(
        """
        SELECT o.OrderId AS orderId, o.Total AS total
        FROM {{schema}}.Orders AS o
        WHERE o.PlacedAt >= @since
        """, parameters).ToList();
}
}
```

FILE: SqlQuery5.sql | SqlQuery
```sql
SELECT o.OrderId AS orderId, o.Total AS total
FROM {{schema}}.Orders AS o
WHERE o.PlacedAt >= @since
```

FILE: FindOrdersPlacedAtQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Shop;

public static class FindOrdersPlacedAtQuery
{
public static List<dynamic> FindOrdersPlacedAt(IDbConnection connection, DateTime placedAt)
{
    var parameters = new DynamicParameters();
        parameters.Add("placedAt", placedAt, DbType.DateTime2);
        return connection.Query(
        """
        SELECT o.OrderId AS orderId, o_customer.Name AS customerName
        FROM {{schema}}.Orders AS o
        INNER JOIN {{schema}}.Customers o_customer ON o.CustomerId = o_customer.CustomerId
        WHERE o.PlacedAt = @placedAt
        """, parameters).ToList();
}
}
```

FILE: SqlQuery6.sql | SqlQuery
```sql
SELECT o.OrderId AS orderId, o_customer.Name AS customerName
FROM {{schema}}.Orders AS o
INNER JOIN {{schema}}.Customers o_customer ON o.CustomerId = o_customer.CustomerId
WHERE o.PlacedAt = @placedAt
```

FILE: FindOrderCountsPerCustomerQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Shop;

public static class FindOrderCountsPerCustomerQuery
{
public static List<dynamic> FindOrderCountsPerCustomer(IDbConnection connection)
{
    return connection.Query(
        """
        SELECT c.CustomerId AS customerId, COUNT(o.OrderId) AS orderCount
        FROM {{schema}}.Customers AS c
        LEFT JOIN {{schema}}.Orders o ON o.CustomerId = c.CustomerId
        GROUP BY c.CustomerId
        """).ToList();
}
}
```

FILE: SqlQuery7.sql | SqlQuery
```sql
SELECT c.CustomerId AS customerId, COUNT(o.OrderId) AS orderCount
FROM {{schema}}.Customers AS c
LEFT JOIN {{schema}}.Orders o ON o.CustomerId = c.CustomerId
GROUP BY c.CustomerId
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
    "Loss (Customer.orders, unit Customer.java, artifact JavaEntity): The initializer 'new ArrayList<>()' is not a literal both languages spell alike; it was dropped.",
    "Loss (Order.lines, unit Order.java, artifact JavaEntity): The initializer 'new ArrayList<>()' is not a literal both languages spell alike; it was dropped.",
    "Loss (Customer): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Customer): The source states SchemaName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Customer.customerId): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Customer.name): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Customer.city): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Customer.name): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Customer.city): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Customer.name): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Customer): The source states PrimaryKey and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Product): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Product): The source states SchemaName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Product.productId): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Product.name): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Product.unitPrice): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Product.name): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Product.unitPrice): The source states PrecisionAndScale and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Product.name): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Product.unitPrice): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Product): The source states PrimaryKey and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Order): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Order): The source states SchemaName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Order.orderId): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Order.placedAt): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Order.total): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Order.placedAt): The source states DatabaseType and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Order.placedAt): The source states PrecisionAndScale and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Order.total): The source states PrecisionAndScale and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Order.customer): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Order.placedAt): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Order.total): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Order): The source states PrimaryKey and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Order.customer): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (OrderLine): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (OrderLine): The source states SchemaName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (OrderLine.lineId): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (OrderLine.quantity): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (OrderLine.order): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (OrderLine.product): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (OrderLine.quantity): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (OrderLine): The source states PrimaryKey and the target has no way to record it; the fact is dropped from the output.",
    "Loss (OrderLine.order): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (OrderLine.product): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Convention (query FindCustomersWithLargeOrders, unit FindCustomersWithLargeOrders.jpql, artifact JpqlQuery): The query selects the entity 'c' alone over a row source that may repeat its row, and Hibernate hands each entity of such a result over once; the query was read as select distinct, which returns those rows.",
    "Convention (query FindProductsInBulkLines, unit FindProductsInBulkLines.jpql, artifact JpqlQuery): The query selects the entity 'p' alone over a row source that may repeat its row, and Hibernate hands each entity of such a result over once; the query was read as select distinct, which returns those rows.",
    "Convention (query FindCustomersWithSmallOrders, unit FindCustomersWithSmallOrders.jpql, artifact JpqlQuery): The query selects the entity 'c' alone over a row source that may repeat its row, and Hibernate hands each entity of such a result over once; the query was read as select distinct, which returns those rows.",
    "Convention (query FindCustomersBuyingChisels, unit FindCustomersBuyingChisels.jpql, artifact JpqlQuery): The query selects the entity 'c' alone over a row source that may repeat its row, and Hibernate hands each entity of such a result over once; the query was read as select distinct, which returns those rows."
  ]
}
```
