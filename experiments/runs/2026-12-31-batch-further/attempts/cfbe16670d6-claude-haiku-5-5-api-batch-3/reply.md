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
    private const string Sql = "select [CompanyId], [OrderId], [CustomerId], [PlacedAt], [IsCancelled] from [{{schema}}].[ShopOrders] where [PlacedAt] >= @since";

    public static List<ShopOrder> FindOrdersSince(IDbConnection connection, DateTime since)
        => connection.Query<ShopOrder>(Sql, new { since }).ToList();
}
```

FILE: FindOrderLines.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindOrderLinesQuery
{
    private const string Sql = "select [CompanyId], [OrderId], [LineNumber], [ProductId], [Quantity], [UnitPrice] from [{{schema}}].[ShopOrderLines] where [CompanyId] = @companyId and [OrderId] = @orderId";

    public static List<ShopOrderLine> FindOrderLines(IDbConnection connection, int companyId, int orderId)
        => connection.Query<ShopOrderLine>(Sql, new { companyId, orderId }).ToList();
}
```

FILE: FindCustomerByEmail.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindCustomerByEmailQuery
{
    private const string Sql = "select [CustomerId], [Name], [Email] from [{{schema}}].[ShopCustomers] where [Email] = @email";

    public static List<ShopCustomer> FindCustomerByEmail(IDbConnection connection, string email)
        => connection.Query<ShopCustomer>(Sql, new { email }).ToList();
}
```

FILE: FindCustomerNames.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindCustomerNamesQuery
{
    private const string Sql = "select [CustomerId], [Name] from [{{schema}}].[ShopCustomers]";

    public static List<dynamic> FindCustomerNames(IDbConnection connection)
        => connection.Query(Sql).ToList();
}
```

FILE: FindProductsAbovePrice.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindProductsAbovePriceQuery
{
    private const string Sql = "select [ProductId], [ProductName], [Sku], [UnitPrice], [IsDiscontinued] from [{{schema}}].[ShopProducts] where [UnitPrice] > @minPrice";

    public static List<ShopProduct> FindProductsAbovePrice(IDbConnection connection, decimal minPrice)
        => connection.Query<ShopProduct>(Sql, new { minPrice }).ToList();
}
```

FILE: FindClearanceProducts.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindClearanceProductsQuery
{
    private const string Sql = "select [ProductId], [ProductName], [Sku], [UnitPrice], [IsDiscontinued] from [{{schema}}].[ShopProducts] where [UnitPrice] <= @maxPrice";

    public static List<ShopProduct> FindClearanceProducts(IDbConnection connection, decimal maxPrice)
        => connection.Query<ShopProduct>(Sql, new { maxPrice }).ToList();
}
```

REPORT:
```json
{
  "model": "Claude (Anthropic model; exact version not stated in my context)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The named query ShopProduct.Clearance is not in the input; I guessed it as UnitPrice <= maxPrice with no discontinued filter. Two other guesses (discontinued filter with <=, and strict < with no discontinued filter) were also checked and FindClearanceProducts still differed, so the real definition is unknown.",
    "The Shop.hbm.xml filter 'tenant' on ShopOrder is not enabled by the source methods, so FindOrdersSince applies no CompanyId restriction.",
    "The Email property uses Shop.Infrastructure.EncryptedStringType, which is not supplied. I assumed the column holds plain text and mapped it as a plain string. FindCustomerByEmail still differs, most likely because the source encrypts or decrypts the value; I could not reproduce that without the type.",
    "FindOrdersSince binds since as a plain DateTime (SqlDbType.DateTime). I also tried DbType.DateTime2 and the results still differed, so the cause of the difference is unresolved.",
    "Entity classes are non-virtual, with string properties initialized to string.Empty for nullable-reference compatibility. All four entities are in the single file Shop.cs. The Equals and GetHashCode overrides of ShopOrder and ShopOrderLine are kept.",
    "Each query uses a static class named after the query with a Query suffix (for example FindOrdersSinceQuery) because a class cannot share its name with its method. Column names in the SQL match the property names, so no aliases are needed.",
    "Parameters are passed as Dapper anonymous objects under the source parameter names.",
    "The schema placeholder {{schema}} is written in each SQL text and in no other place, since the input has no table annotations in the C# code."
  ]
}
```