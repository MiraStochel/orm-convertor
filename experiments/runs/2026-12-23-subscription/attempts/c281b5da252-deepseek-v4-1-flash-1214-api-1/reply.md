FILE: Shop.cs | CSharpEntity
```csharp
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
using System.Data;
using Dapper;

namespace Shop;

public static class FindOrdersSinceQuery
{
    public static List<ShopOrder> FindOrdersSince(IDbConnection connection, DateTime since)
    {
        const string sql = "SELECT CompanyId, OrderId, CustomerId, PlacedAt, IsCancelled FROM [{{schema}}].[ShopOrders] WHERE PlacedAt >= @since";
        return connection.Query<ShopOrder>(sql, new { since }).ToList();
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
    {
        const string sql = "SELECT CompanyId, OrderId, LineNumber, ProductId, Quantity, UnitPrice FROM [{{schema}}].[ShopOrderLines] WHERE CompanyId = @companyId AND OrderId = @orderId";
        return connection.Query<ShopOrderLine>(sql, new { companyId, orderId }).ToList();
    }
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
    {
        const string sql = "SELECT CustomerId, Name, Email FROM [{{schema}}].[ShopCustomers] WHERE Email = @email";
        return connection.Query<ShopCustomer>(sql, new { email }).ToList();
    }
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
    {
        const string sql = "SELECT CustomerId, Name FROM [{{schema}}].[ShopCustomers]";
        return connection.Query<dynamic>(sql).ToList();
    }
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
    {
        const string sql = "SELECT ProductId, ProductName, Sku, UnitPrice, IsDiscontinued FROM [{{schema}}].[ShopProducts] WHERE UnitPrice > @minPrice";
        return connection.Query<ShopProduct>(sql, new { minPrice }).ToList();
    }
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
    {
        const string sql = "SELECT ProductId, ProductName, Sku, UnitPrice, IsDiscontinued FROM [{{schema}}].[ShopProducts] WHERE IsDiscontinued = 1 AND UnitPrice <= @maxPrice";
        return connection.Query<ShopProduct>(sql, new { maxPrice }).ToList();
    }
}
```
REPORT:
```json
{
  "model": "OpenAI GPT-5 (exact minor version not exposed in this conversation)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The implementation of Shop.Infrastructure.EncryptedStringType was not supplied. It is assumed to store and return the Email string unchanged for the purposes of materialization and equality comparison, so the translated query compares Email directly with the supplied string.",
    "The definition of the named query ShopProduct.Clearance was not supplied. It is assumed to select mapped ShopProduct rows where IsDiscontinued is true and UnitPrice is less than or equal to maxPrice.",
    "The mapped NHibernate tenant filter on ShopOrder is assumed not to be enabled for the source calls, because the repository methods neither enable it nor receive a tenant filter parameter; therefore the translated FindOrdersSince query does not filter on CompanyId.",
    "Each query wrapper class was given a distinct name derived from its query method so that every query file can contain one public static class and all files compile together without duplicate type names."
  ]
}
```