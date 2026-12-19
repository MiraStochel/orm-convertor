FILE: Customer.cs | CSharpEntity
```csharp
namespace Shop;

public class Customer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = "";
    public string? City { get; set; }
}
```

FILE: Product.cs | CSharpEntity
```csharp
namespace Shop;

public class Product
{
    public int ProductId { get; set; }
    public string Name { get; set; } = "";
    public decimal UnitPrice { get; set; }
}
```

FILE: Order.cs | CSharpEntity
```csharp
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
using Dapper;
using System.Data;

namespace Shop;

public static class FindCustomersWithLargeOrdersQuery
{
    public static List<Customer> FindCustomersWithLargeOrders(IDbConnection connection)
    {
        const string sql = @"
select c.[CustomerId], c.[Name], c.[City]
from [{{schema}}].[Customers] c
join [{{schema}}].[Orders] o on o.[CustomerId] = c.[CustomerId]
where o.[Total] >= 1000";
        return connection.Query<Customer>(sql).ToList();
    }
}
```

FILE: FindProductsInBulkLines.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindProductsInBulkLinesQuery
{
    public static List<Product> FindProductsInBulkLines(IDbConnection connection)
    {
        const string sql = @"
select p.[ProductId], p.[Name], p.[UnitPrice]
from [{{schema}}].[OrderLines] l
join [{{schema}}].[Products] p on p.[ProductId] = l.[ProductId]
where l.[Quantity] >= 5";
        return connection.Query<Product>(sql).ToList();
    }
}
```

FILE: FindCustomersWithSmallOrders.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindCustomersWithSmallOrdersQuery
{
    public static List<Customer> FindCustomersWithSmallOrders(IDbConnection connection)
    {
        const string sql = @"
select c.[CustomerId], c.[Name], c.[City]
from [{{schema}}].[Customers] c
join [{{schema}}].[Orders] o on o.[CustomerId] = c.[CustomerId]
where o.[Total] < 500";
        return connection.Query<Customer>(sql).ToList();
    }
}
```

FILE: FindCustomersBuyingChisels.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindCustomersBuyingChiselsQuery
{
    public static List<Customer> FindCustomersBuyingChisels(IDbConnection connection)
    {
        const string sql = @"
select c.[CustomerId], c.[Name], c.[City]
from [{{schema}}].[Customers] c
cross join [{{schema}}].[OrderLines] l
join [{{schema}}].[Orders] o on o.[OrderId] = l.[OrderId]
join [{{schema}}].[Products] p on p.[ProductId] = l.[ProductId]
where o.[CustomerId] = c.[CustomerId]
  and p.[Name] = 'Chisel'";
        return connection.Query<Customer>(sql).ToList();
    }
}
```

FILE: FindOrdersPlacedSince.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindOrdersPlacedSinceQuery
{
    public static List<dynamic> FindOrdersPlacedSince(IDbConnection connection, DateTime since)
    {
        const string sql = @"
select o.[OrderId] as orderId, o.[Total] as total
from [{{schema}}].[Orders] o
where o.[PlacedAt] >= @since";
        var parameters = new DynamicParameters();
        parameters.Add("since", since, DbType.DateTime2);
        return connection.Query(sql, parameters).ToList();
    }
}
```

FILE: FindOrdersPlacedAt.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindOrdersPlacedAtQuery
{
    public static List<dynamic> FindOrdersPlacedAt(IDbConnection connection, DateTime placedAt)
    {
        const string sql = @"
select o.[OrderId] as orderId, c.[Name] as customerName
from [{{schema}}].[Orders] o
join [{{schema}}].[Customers] c on c.[CustomerId] = o.[CustomerId]
where o.[PlacedAt] = @placedAt";
        var parameters = new DynamicParameters();
        parameters.Add("placedAt", placedAt, DbType.DateTime2);
        return connection.Query(sql, parameters).ToList();
    }
}
```

FILE: FindOrderCountsPerCustomer.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindOrderCountsPerCustomerQuery
{
    public static List<dynamic> FindOrderCountsPerCustomer(IDbConnection connection)
    {
        const string sql = @"
select c.[CustomerId] as customerId, count_big(o.[OrderId]) as orderCount
from [{{schema}}].[Customers] c
left join [{{schema}}].[Orders] o on o.[CustomerId] = c.[CustomerId]
group by c.[CustomerId]";
        return connection.Query(sql).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude (Anthropic), model version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity properties are PascalCase, named after the columns. The Java camelCase names differ only in the first letter, and Dapper matches case-insensitively.",
    "The @ManyToOne and @OneToMany navigation properties are left out of the entity classes. Dapper does not map them. The foreign keys are exposed as int properties (Order.CustomerId, OrderLine.OrderId, OrderLine.ProductId).",
    "Each query class is named <Method>Query, because a C# class cannot contain a member with its own name. The method names and parameter names are those of the source queries.",
    "The HQL inner joins on entities return one row per joined row, with no DISTINCT. The SQL does the same, so duplicate customers or products are kept.",
    "DateTime parameters are sent as DbType.DateTime2 through DynamicParameters. The default DateTime mapping is the less precise datetime type, which would break equality and range comparisons against datetime2(7) columns.",
    "HQL count(o) returns a long. The SQL uses COUNT_BIG so that orderCount is a long too. count(o) counts o.OrderId, which is never null for a matched order, so customers without orders get 0.",
    "The implicit join in FindOrdersPlacedAt (o.customer.name) is an inner join, because the association is non-optional.",
    "The comma join in FindCustomersBuyingChisels is written as CROSS JOIN with inner joins to Orders and Products, filtered by the same conditions as the HQL. Hibernate would join the same tables through l.order.customer and l.product.name.",
    "Projection queries return List<dynamic>. Their members are named by the aliases: orderId, total, customerName, customerId, orderCount.",
    "The schema placeholder {{schema}} is written in every table reference in the SQL texts, as the rules require. The entity classes carry no table annotation, because Dapper does not need one."
  ]
}
```