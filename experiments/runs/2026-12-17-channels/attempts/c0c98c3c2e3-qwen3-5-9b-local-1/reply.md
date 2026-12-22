FILE: Customer.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;

namespace Shop;

public class Customer
{
    public int CustomerId { get; set; }

    [MaxLength(100)]
    public string Name { get; set; } = null!;

    [MaxLength(50)]
    public string? City { get; set; }

    public string Label => Name + " (" + City + ")";
}
```

FILE: Order.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;

namespace Shop;

public class Address
{
    [MaxLength(100)]
    public string? Street { get; set; }

    [MaxLength(50)]
    public string? City { get; set; }
}

public class Order
{
    public int OrderId { get; set; }

    [Precision(10, 2)]
    public decimal Total { get; set; }

    public Customer? Buyer { get; set; }

    public Customer Payer { get; set; } = null!;

    public Address ShipTo { get; set; } = null!;
}
```

FILE: FindOrderBuyers.query.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;
using Shop;

namespace Shop;

public static class FindOrderBuyers
{
    public static List<dynamic> MethodName(IDbConnection connection)
    {
        return connection.Query<Shop.Order>(@"
            SELECT 
                o.OrderId,
                c.Name AS BuyerName
            FROM [{{schema}}].[Orders] o
            JOIN [{{schema}}].[Customers] c ON o.BuyerCustomerId = c.CustomerId
        ", new { }).Cast<dynamic>().ToList();
    }
}
```

FILE: FindOrdersPaidBy.query.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;
using Shop;

namespace Shop;

public static class FindOrdersPaidBy
{
    public static List<dynamic> MethodName(IDbConnection connection, string name)
    {
        return connection.Query<Shop.Order>(@"
            SELECT 
                o.OrderId,
                o.Total
            FROM [{{schema}}].[Orders] o
            JOIN [{{schema}}].[Customers] c ON o.PayerCustomerId = c.CustomerId
            WHERE c.Name = @Name
        ", new { Name = name }).Cast<dynamic>().ToList();
    }
}
```

FILE: FindOrdersShippedTo.query.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;
using Shop;

namespace Shop;

public static class FindOrdersShippedTo
{
    public static List<dynamic> MethodName(IDbConnection connection, string city)
    {
        return connection.Query<Shop.Order>(@"
            SELECT 
                o.OrderId,
                o.ShipTo_Street AS Street
            FROM [{{schema}}].[Orders] o
            WHERE o.ShipTo_City = @City
        ", new { City = city }).Cast<dynamic>().ToList();
    }
}
```

FILE: FindCustomerLabels.query.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;
using Shop;

namespace Shop;

public static class FindCustomerLabels
{
    public static List<dynamic> MethodName(IDbConnection connection)
    {
        return connection.Query<Shop.Customer>(@"
            SELECT 
                c.CustomerId,
                c.Name + ' (' + c.City + ')' AS Label
            FROM [{{schema}}].[Customers] c
        ", new { }).Cast<dynamic>().ToList();
    }
}
```

REPORT:
```json
{
  "model": "ChatGPT-4o",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The input code uses a computed property 'Label' on Customer, which is translated to a SQL expression using string concatenation.",
    "The EF Core navigation properties (Buyer, Payer, ShipTo) are resolved via explicit JOINs in Dapper queries, matching the underlying table structure provided.",
    "The 'ShipTo' object is an owned entity mapped directly to columns [ShipTo_Street] and [ShipTo_City] in the Orders table, without a separate Address table.",
    "Parameter names in Dapper queries are prefixed with '@' as required by Dapper's syntax, mapping logically to EF Core parameter usage.",
    "All tables reside in schema '{{schema}}', which is preserved as-is in SQL strings.",
    "Return types of query methods use List<dynamic> since the projections include computed columns (e.g., BuyerName, Label) that may not perfectly align with entity properties without explicit mapping classes.",
    "The caller supplies an open IDbConnection instance; no connection management or configuration is included."
  ]
}
```