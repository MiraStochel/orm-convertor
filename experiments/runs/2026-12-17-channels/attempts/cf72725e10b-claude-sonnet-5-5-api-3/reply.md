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
select c.[CustomerId] as CustomerId, c.[Name] as Name, c.[City] as City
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
select p.[ProductId] as ProductId, p.[Name] as Name, p.[UnitPrice] as UnitPrice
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
select c.[CustomerId] as CustomerId, c.[Name] as Name, c.[City] as City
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
select c.[CustomerId] as CustomerId, c.[Name] as Name, c.[City] as City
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
    "A C# class cannot have a member with its own name, so each query class is named <QueryName>Query and the method keeps the query name.",
    "Entity navigation properties and collections (Customer.Orders, Order.Customer, Order.Lines, OrderLine.Order, OrderLine.Product) are left out. The entities carry only the column-backed properties (CustomerId, OrderId and ProductId foreign keys as int), because Dapper does not map navigation.",
    "Nullable City is string?. Non-null string columns default to an empty string.",
    "The HQL inner joins are translated as inner joins without DISTINCT, so duplicate rows appear exactly as in Hibernate.",
    "In FindCustomersBuyingChisels the implicit paths l.order.customer and l.product.name become inner joins to Orders and Products, plus a cross join of Customers and OrderLines, as Hibernate generates them.",
    "DateTime parameters are sent as DbType.DateTime2 so that comparisons against the DATETIME2(7) column keep full precision. Dapper's default would be datetime.",
    "Hibernate's count(o) returns a Long, so the SQL uses COUNT_BIG(o.OrderId), which returns bigint (long in C#). It counts only non-null order ids, so customers without orders get 0.",
    "Projection aliases keep the exact case of the HQL select aliases (orderId, total, customerName, customerId, orderCount).",
    "String comparison with 'Chisel' uses the database's default collation, as in the source.",
    "The query methods return the Dapper result materialised with ToList(). The projections return List<dynamic>."
  ]
}
```