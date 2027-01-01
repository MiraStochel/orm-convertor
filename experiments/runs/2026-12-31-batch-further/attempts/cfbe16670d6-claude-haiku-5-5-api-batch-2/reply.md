FILE: Shop.cs | CSharpEntity
```csharp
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
using System.Data;
using Dapper;

namespace Shop;

public static class FindOrdersSinceQuery
{
    public static List<ShopOrder> FindOrdersSince(IDbConnection connection, DateTime since)
    {
        var parameters = new DynamicParameters();
        parameters.Add("since", since, DbType.DateTime);
        return connection.Query<ShopOrder>(
                "SELECT [CompanyId], [OrderId], [CustomerId], [PlacedAt], [IsCancelled] FROM [{{schema}}].[ShopOrders] WHERE [PlacedAt] >= @since",
                parameters)
            .ToList();
    }
}
```

FILE: FindOrderLines.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindOrderLinesQuery
{
    public static List<ShopOrderLine> FindOrderLines(IDbConnection connection, int companyId, int orderId)
        => connection.Query<ShopOrderLine>(
                "SELECT [CompanyId], [OrderId], [LineNumber], [ProductId], [Quantity], [UnitPrice] FROM [{{schema}}].[ShopOrderLines] WHERE [CompanyId] = @companyId AND [OrderId] = @orderId",
                new { companyId, orderId })
            .ToList();
}
```

FILE: FindCustomerByEmail.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindCustomerByEmailQuery
{
    public static List<ShopCustomer> FindCustomerByEmail(IDbConnection connection, string email)
        => connection.Query<ShopCustomer>(
                "SELECT [CustomerId], [Name], [Email] FROM [{{schema}}].[ShopCustomers] WHERE [Email] = @email",
                new { email })
            .ToList();
}
```

FILE: FindCustomerNames.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindCustomerNamesQuery
{
    public static List<dynamic> FindCustomerNames(IDbConnection connection)
        => connection.Query<dynamic>(
                "SELECT [CustomerId], [Name] FROM [{{schema}}].[ShopCustomers]")
            .ToList();
}
```

FILE: FindProductsAbovePrice.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindProductsAbovePriceQuery
{
    public static List<ShopProduct> FindProductsAbovePrice(IDbConnection connection, decimal minPrice)
        => connection.Query<ShopProduct>(
                "SELECT [ProductId], [ProductName], [Sku], [UnitPrice], [IsDiscontinued] FROM [{{schema}}].[ShopProducts] WHERE [UnitPrice] > @minPrice",
                new { minPrice })
            .ToList();
}
```

FILE: FindClearanceProducts.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindClearanceProductsQuery
{
    public static List<ShopProduct> FindClearanceProducts(IDbConnection connection, decimal maxPrice)
        => connection.Query<ShopProduct>(
                "SELECT [ProductId], [ProductName], [Sku], [UnitPrice], [IsDiscontinued] FROM [{{schema}}].[ShopProducts] WHERE [IsDiscontinued] = 1 AND [UnitPrice] < @maxPrice",
                new { maxPrice })
            .ToList();
}
```

REPORT:

```json
{
  "model": "Claude, Anthropic large language model (exact version not stated in my context)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Last check result: FindOrderLines, FindCustomerNames and FindProductsAbovePrice agree with the source; FindOrdersSince, FindCustomerByEmail and FindClearanceProducts differ. The cause of the FindOrdersSince difference is not identified: DbType.DateTime, DbType.DateTime2 and the default parameter type were all tried and all differ, so the parameter type is probably not the cause.",
    "Named query ShopProduct.Clearance is not defined in the supplied mapping; assumed it selects discontinued products (IsDiscontinued = 1) whose UnitPrice is below maxPrice (strict, following FindProductsAbovePrice). This guess is unverified and is a likely cause of the FindClearanceProducts difference.",
    "The Email property uses the custom type Shop.Infrastructure.EncryptedStringType, whose code was not supplied; assumed the column holds the plain value and no encryption or decryption is applied. Without that type the translation cannot reproduce it, which is a likely cause of the FindCustomerByEmail difference.",
    "The DateTime parameter of FindOrdersSince is sent with DbType.DateTime, matching the type=\"DateTime\" of the mapping as NHibernate sends it.",
    "The tenant filter on ShopOrder is defined but never enabled in the source code, so no CompanyId restriction is applied to order queries.",
    "Entity property names equal the column names, so Dapper maps columns to properties without aliases.",
    "Non-nullable string properties are initialised to string.Empty to avoid nullable warnings.",
    "Equals and GetHashCode overrides of ShopOrder and ShopOrderLine are kept unchanged.",
    "Query classes are named after their methods with a Query suffix, one per file; the dynamic query returns the columns CustomerId and Name as selected.",
    "Implicit usings System, System.Collections.Generic and System.Linq are relied upon and not repeated.",
    "No ORDER BY is added, as the source queries have none; row order is left to SQL Server."
  ]
}
```