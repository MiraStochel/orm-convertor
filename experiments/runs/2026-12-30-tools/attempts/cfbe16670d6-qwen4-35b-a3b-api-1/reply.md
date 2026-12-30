FILE: Shop.cs | CSharpEntity

```csharp
namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = null!;
    public string Email { get; set; } = null!;
}

public class ShopProduct
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = null!;
    public string Sku { get; set; } = null!;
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

public static class FindOrdersSinceQuery
{
    public static List<ShopOrder> FindOrdersSince(IDbConnection connection, DateTime since)
    {
        const string sql = "SELECT CompanyId, OrderId, CustomerId, PlacedAt, IsCancelled FROM {{schema}}.ShopOrders WHERE PlacedAt >= @since";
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

public static class FindOrderLinesQuery
{
    public static List<ShopOrderLine> FindOrderLines(IDbConnection connection, int companyId, int orderId)
    {
        const string sql = "SELECT CompanyId, OrderId, LineNumber, ProductId, Quantity, UnitPrice FROM {{schema}}.ShopOrderLines WHERE CompanyId = @companyId AND OrderId = @orderId";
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

public static class FindCustomerByEmailQuery
{
    public static List<ShopCustomer> FindCustomerByEmail(IDbConnection connection, string email)
    {
        const string sql = "SELECT CustomerId, Name, Email FROM {{schema}}.ShopCustomers WHERE Email = @email";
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

public static class FindCustomerNamesQuery
{
    public static List<dynamic> FindCustomerNames(IDbConnection connection)
    {
        const string sql = "SELECT CustomerId, Name FROM {{schema}}.ShopCustomers";
        return connection.Query(sql).ToList();
    }
}
```

FILE: FindProductsAbovePrice.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindProductsAbovePriceQuery
{
    public static List<ShopProduct> FindProductsAbovePrice(IDbConnection connection, decimal minPrice)
    {
        const string sql = "SELECT ProductId, ProductName, Sku, UnitPrice, IsDiscontinued FROM {{schema}}.ShopProducts WHERE UnitPrice > @minPrice";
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

public static class FindClearanceProductsQuery
{
    public static List<ShopProduct> FindClearanceProducts(IDbConnection connection, decimal maxPrice)
    {
        const string sql = "SELECT ProductId, ProductName, Sku, UnitPrice, IsDiscontinued FROM {{schema}}.ShopProducts WHERE UnitPrice <= @maxPrice";
        return connection.Query<ShopProduct>(sql, new { maxPrice }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic assistant)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The named query 'ShopProduct.Clearance' is not defined in the input, so its SQL was reconstructed as 'SELECT ... FROM {{schema}}.ShopProducts WHERE UnitPrice <= @maxPrice', the complement of FindProductsAbovePrice, mirroring the parameter name maxPrice.",
    "The custom Hibernate type Shop.Infrastructure.EncryptedStringType on ShopCustomers.Email could not be reproduced with Dapper (no type handlers registered per the caller's environment), so the Email column is read as a plain string; this assumes the stored values are comparable as plain strings in the test data.",
    "The HQL queries have no ORDER BY, and the Dapper translations likewise impose no ordering; row order is left to SQL Server.",
    "Entity properties kept their names and types; 'virtual' was dropped (not needed by Dapper) and non-nullable string properties are initialised with null! to satisfy nullable reference types.",
    "FindCustomerNames returns List<dynamic> via the non-generic Dapper Query, whose rows expose the columns CustomerId and Name.",
    "Each query lives in its own file with a static class named after the query method plus 'Query', since the required form is one public static method per CSharpQuery file."
  ]
}
```