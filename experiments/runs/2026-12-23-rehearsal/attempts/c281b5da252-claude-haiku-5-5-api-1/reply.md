FILE: Shop.cs | CSharpEntity
```csharp
using System;

namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
}

public class ShopProduct
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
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
using Dapper;
using System.Data;

namespace Shop;

public static class FindOrdersSinceQuery
{
    public static List<ShopOrder> FindOrdersSince(IDbConnection connection, DateTime since)
        => connection.Query<ShopOrder>(
            @"SELECT [CompanyId], [OrderId], [CustomerId], [PlacedAt], [IsCancelled]
              FROM [{{schema}}].[ShopOrders]
              WHERE [PlacedAt] >= @since
              ORDER BY [CompanyId], [OrderId];",
            new { since }).ToList();
}
```

FILE: FindOrderLines.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindOrderLinesQuery
{
    public static List<ShopOrderLine> FindOrderLines(IDbConnection connection, int companyId, int orderId)
        => connection.Query<ShopOrderLine>(
            @"SELECT [CompanyId], [OrderId], [LineNumber], [ProductId], [Quantity], [UnitPrice]
              FROM [{{schema}}].[ShopOrderLines]
              WHERE [CompanyId] = @companyId AND [OrderId] = @orderId
              ORDER BY [LineNumber];",
            new { companyId, orderId }).ToList();
}
```

FILE: FindCustomerByEmail.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindCustomerByEmailQuery
{
    public static List<ShopCustomer> FindCustomerByEmail(IDbConnection connection, string email)
        => connection.Query<ShopCustomer>(
            @"SELECT [CustomerId], [Name], [Email]
              FROM [{{schema}}].[ShopCustomers]
              WHERE [Email] = @email
              ORDER BY [CustomerId];",
            new { email }).ToList();
}
```

FILE: FindCustomerNames.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindCustomerNamesQuery
{
    public static List<dynamic> FindCustomerNames(IDbConnection connection)
        => connection.Query<dynamic>(
            @"SELECT [CustomerId], [Name]
              FROM [{{schema}}].[ShopCustomers]
              ORDER BY [CustomerId];",
            new { }).ToList();
}
```

FILE: FindProductsAbovePrice.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindProductsAbovePriceQuery
{
    public static List<ShopProduct> FindProductsAbovePrice(IDbConnection connection, decimal minPrice)
        => connection.Query<ShopProduct>(
            @"SELECT [ProductId], [ProductName], [Sku], [UnitPrice], [IsDiscontinued]
              FROM [{{schema}}].[ShopProducts]
              WHERE [UnitPrice] > @minPrice
              ORDER BY [ProductId];",
            new { minPrice }).ToList();
}
```

FILE: FindClearanceProducts.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindClearanceProductsQuery
{
    public static List<ShopProduct> FindClearanceProducts(IDbConnection connection, decimal maxPrice)
        => connection.Query<ShopProduct>(
            @"SELECT [ProductId], [ProductName], [Sku], [UnitPrice], [IsDiscontinued]
              FROM [{{schema}}].[ShopProducts]
              WHERE [IsDiscontinued] = 1 AND [UnitPrice] <= @maxPrice
              ORDER BY [ProductId];",
            new { maxPrice }).ToList();
}
```

REPORT:
```json
{
  "model": "Claude, made by Anthropic (exact model version not stated in my context)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "FindClearanceProducts: the named query 'ShopProduct.Clearance' is not in the input (the mapping file has no query element). Its HQL is unknown. The translation assumes clearance means discontinued products with UnitPrice <= maxPrice. If the real named query differs, this query's rows will not match and the SQL must be corrected.",
    "FindCustomerByEmail: the Email property is mapped with the type Shop.Infrastructure.EncryptedStringType, whose code is not in the input. If it encrypts or transforms the stored value, the stored ciphertext will not equal a plain comparison, and Dapper returns the raw stored value instead of the decrypted one. The translation compares and returns the raw column, so it matches the NHibernate result only if that type stores plain text. It cannot reproduce an unknown encryption.",
    "Ordering: the HQL queries have no order by, so their order is undefined. The translations add ORDER BY on the primary key (or LineNumber for order lines) to make results deterministic. This does not change which rows are returned.",
    "The 'tenant' filter is defined in the mapping, but no input code calls EnableFilter, so no filter is applied in the translation. The condition CompanyId = :companyId is therefore not added to any query.",
    "FindOrdersSince: DateTime parameters are sent by Dapper and SqlClient as datetime, the same DbType NHibernate's DateTime type uses, so the comparison with the datetime2(3) column behaves the same.",
    "FindProductsAbovePrice and FindClearanceProducts: decimal parameters are sent as decimal with the scale of the value, while NHibernate's default decimal parameter has a different scale. These agree for values with at most 4 decimal places, which the DECIMAL(18,4) column can hold, and differ only for values with more decimal places.",
    "String parameters are sent as nvarchar by both NHibernate and Dapper. Email is compared as in HQL, with the same collation.",
    "Entity classes: the 'virtual' modifiers are removed, since no proxies are used. The Equals and GetHashCode overrides of ShopOrder and ShopOrderLine are kept as they are in the input. String properties are initialized to string.Empty to satisfy nullable reference types. All four entity classes are kept in one file, Shop.cs, as in the input.",
    "Query files do not repeat 'using System;' or 'using System.Collections.Generic;' because the caller supplies those as implicit usings. Each query class is named after its source method with a 'Query' suffix, and each method is named after its source method, as requested.",
    "FindCustomerNames returns List<dynamic> rows from Dapper's dynamic mapping, with the columns CustomerId and Name.",
    "The schema placeholder {{schema}} is written in every SQL text and is not replaced by the translation itself.",
    "Column names match the property names exactly, so Dapper's default mapping is used without any type map."
  ]
}
```