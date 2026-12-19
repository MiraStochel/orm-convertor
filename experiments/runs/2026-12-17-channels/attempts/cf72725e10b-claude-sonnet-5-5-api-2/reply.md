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
    private const string Sql = @"
select c.CustomerId, c.Name, c.City
from [{{schema}}].[Customers] c
inner join [{{schema}}].[Orders] o on o.CustomerId = c.CustomerId
where o.Total >= 1000";

    public static List<Customer> FindCustomersWithLargeOrders(IDbConnection connection)
    {
        return connection.Query<Customer>(Sql).ToList();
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
    private const string Sql = @"
select p.ProductId, p.Name, p.UnitPrice
from [{{schema}}].[OrderLines] l
inner join [{{schema}}].[Products] p on p.ProductId = l.ProductId
where l.Quantity >= 5";

    public static List<Product> FindProductsInBulkLines(IDbConnection connection)
    {
        return connection.Query<Product>(Sql).ToList();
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
    private const string Sql = @"
select c.CustomerId, c.Name, c.City
from [{{schema}}].[Customers] c
inner join [{{schema}}].[Orders] o on o.CustomerId = c.CustomerId
where o.Total < 500";

    public static List<Customer> FindCustomersWithSmallOrders(IDbConnection connection)
    {
        return connection.Query<Customer>(Sql).ToList();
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
    private const string Sql = @"
select c.CustomerId, c.Name, c.City
from [{{schema}}].[Customers] c
inner join [{{schema}}].[Orders] o on o.CustomerId = c.CustomerId
inner join [{{schema}}].[OrderLines] l on l.OrderId = o.OrderId
inner join [{{schema}}].[Products] p on p.ProductId = l.ProductId
where p.Name = N'Chisel'";

    public static List<Customer> FindCustomersBuyingChisels(IDbConnection connection)
    {
        return connection.Query<Customer>(Sql).ToList();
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
    private const string Sql = @"
select o.OrderId as orderId, o.Total as total
from [{{schema}}].[Orders] o
where o.PlacedAt >= @since";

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
using Dapper;
using System.Data;

namespace Shop;

public static class FindOrdersPlacedAtQuery
{
    private const string Sql = @"
select o.OrderId as orderId, cu.Name as customerName
from [{{schema}}].[Orders] o
inner join [{{schema}}].[Customers] cu on cu.CustomerId = o.CustomerId
where o.PlacedAt = @placedAt";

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
using Dapper;
using System.Data;

namespace Shop;

public static class FindOrderCountsPerCustomerQuery
{
    private const string Sql = @"
select c.CustomerId as customerId, count_big(o.OrderId) as orderCount
from [{{schema}}].[Customers] c
left join [{{schema}}].[Orders] o on o.CustomerId = c.CustomerId
group by c.CustomerId";

    public static List<dynamic> FindOrderCountsPerCustomer(IDbConnection connection)
    {
        return connection.Query(Sql).ToList();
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
    "Entity classes carry only column-backed properties; the Java collection properties (Customer.orders, Order.lines) are omitted, and the many-to-one associations Order.customer, OrderLine.order and OrderLine.product are mapped as the foreign key columns CustomerId, OrderId and ProductId (int), since Dapper reads columns.",
    "Each query class is named <QueryName>Query, because a C# class cannot have a member with its own name. The method keeps the query name.",
    "HQL joins without distinct return one root entity per joined row in Hibernate 6 and later, so the entity queries keep the duplicates and use no DISTINCT.",
    "The implicit cross join with path navigation in FindCustomersBuyingChisels is written as equivalent inner joins (Customers, Orders, OrderLines, Products). It returns the same rows, one per matching order line.",
    "The string literal 'Chisel' is written as N'Chisel' because the columns are NVARCHAR.",
    "DateTime parameters are passed as DbType.DateTime2 through DynamicParameters. The default DbType.DateTime would round to datetime precision and break comparisons against DATETIME2(7) columns.",
    "HQL count returns a Long, so the SQL uses COUNT_BIG to give a 64-bit value. It counts o.OrderId so that customers without orders get 0.",
    "Projection results use the lower-case or camel-case aliases of the source select list (orderId, total, customerName, customerId, orderCount) as dynamic members.",
    "Nullable reference types: City is string?, Name is initialised to an empty string.",
    "The Hibernate mapping of Order.placedAt as LocalDateTime maps to DateTime in C#."
  ]
}
```