FILE: Shop.cs | CSharpEntity
```csharp
using System;

namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; }
    public string Email { get; set; }
}

public class ShopProduct
{
    public int ProductId { get; set; }
    public string ProductName { get; set; }
    public string Sku { get; set; }
    public decimal UnitPrice { get; set; }
    public bool IsDiscontinued { get; set; }
}

public class ShopOrder
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int CustomerId { get; set; }
    public DateTime PlacedAt { get; set; }
    public bool IsCancelled { get; set; }

    public override bool Equals(object? obj)
        => obj is ShopOrder other && other.CompanyId == CompanyId && other.OrderId == OrderId;

    public override int GetHashCode() => HashCode.Combine(CompanyId, OrderId);
}

public class ShopOrderLine
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int LineNumber { get; set; }
    public int ProductId { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }

    public override bool Equals(object? obj)
        => obj is ShopOrderLine other && other.CompanyId == CompanyId && other.OrderId == OrderId && other.LineNumber == LineNumber;

    public override int GetHashCode() => HashCode.Combine(CompanyId, OrderId, LineNumber);
}
```

FILE: FindOrdersSince.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindOrdersSinceQueries
{
    public static List<ShopOrder> FindOrdersSince(IDbConnection connection, DateTime since)
    {
        const string sql =
            "SELECT [CompanyId], [OrderId], [CustomerId], [PlacedAt], [IsCancelled] " +
            "FROM {{schema}}.ShopOrders " +
            "WHERE [PlacedAt] >= @since";
        return connection.Query<ShopOrder>(sql, new { since }).ToList();
    }
}
```

FILE: FindOrderLines.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindOrderLinesQueries
{
    public static List<ShopOrderLine> FindOrderLines(IDbConnection connection, int companyId, int orderId)
    {
        const string sql =
            "SELECT [CompanyId], [OrderId], [LineNumber], [ProductId], [Quantity], [UnitPrice] " +
            "FROM {{schema}}.ShopOrderLines " +
            "WHERE [CompanyId] = @companyId AND [OrderId] = @orderId";
        return connection.Query<ShopOrderLine>(sql, new { companyId, orderId }).ToList();
    }
}
```

FILE: FindCustomerByEmail.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindCustomerByEmailQueries
{
    public static List<ShopCustomer> FindCustomerByEmail(IDbConnection connection, string email)
    {
        const string sql =
            "SELECT [CustomerId], [Name], [Email] " +
            "FROM {{schema}}.ShopCustomers " +
            "WHERE [Email] = @email";
        return connection.Query<ShopCustomer>(sql, new { email }).ToList();
    }
}
```

FILE: FindCustomerNames.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindCustomerNamesQueries
{
    public static List<dynamic> FindCustomerNames(IDbConnection connection)
    {
        const string sql =
            "SELECT [CustomerId], [Name] " +
            "FROM {{schema}}.ShopCustomers";
        return connection.Query<dynamic>(sql).ToList();
    }
}
```

FILE: FindProductsAbovePrice.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindProductsAbovePriceQueries
{
    public static List<ShopProduct> FindProductsAbovePrice(IDbConnection connection, decimal minPrice)
    {
        const string sql =
            "SELECT [ProductId], [ProductName], [Sku], [UnitPrice], [IsDiscontinued] " +
            "FROM {{schema}}.ShopProducts " +
            "WHERE [UnitPrice] > @minPrice";
        return connection.Query<ShopProduct>(sql, new { minPrice }).ToList();
    }
}
```

FILE: FindClearanceProducts.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindClearanceProductsQueries
{
    public static List<ShopProduct> FindClearanceProducts(IDbConnection connection, decimal maxPrice)
    {
        const string sql =
            "SELECT [ProductId], [ProductName], [Sku], [UnitPrice], [IsDiscontinued] " +
            "FROM {{schema}}.ShopProducts " +
            "WHERE [IsDiscontinued] = 1 AND [UnitPrice] <= @maxPrice";
        return connection.Query<ShopProduct>(sql, new { maxPrice }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Qwen (Qwen3.8)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The named query 'ShopProduct.Clearance' referenced by GetNamedQuery is not defined in the input, so its body is unknown; I assumed a clearance query selects discontinued products with UnitPrice <= maxPrice: WHERE IsDiscontinued = 1 AND UnitPrice <= @maxPrice.",
    "The custom Hibernate type Shop.Infrastructure.EncryptedStringType for ShopCustomers.Email cannot be reproduced in Dapper (the encryption implementation is not given); the translation compares the Email column to the parameter as a plain string. If the stored values were encrypted by the NHibernate type, the input itself is not reproducible without that library; the table column is VARCHAR(200) and is treated as plaintext.",
    "The 'tenant' filter (CompanyId = :companyId) is only applied in Hibernate when a session explicitly enables it; no source query enables it, so no filtering was added to FindOrdersSince or FindOrderLines.",
    "Each query selects its table's columns explicitly rather than SELECT *, with the schema {{schema}} qualified, so column names match the entity property names for Dapper's default matching.",
    "Dapper's dynamic support is used for FindCustomerNames: connection.Query<dynamic> returns DapperRow instances whose columns are CustomerId and Name, matching the object[] projection of the source.",
    "Parameter names in SQL are the source HQL parameter names lowercased after the colon (since, companyId, orderId, email, minPrice, maxPrice), passed as anonymous objects; names match the source method parameters as required.",
    "Entity classes keep the Equals/GetHashCode overrides of the input; they are harmless for Dapper materialization."
  ]
}
```