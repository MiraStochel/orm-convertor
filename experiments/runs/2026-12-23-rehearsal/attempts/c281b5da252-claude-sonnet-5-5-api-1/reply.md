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
}

public class ShopOrderLine
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int LineNumber { get; set; }
    public int ProductId { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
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
        const string sql = @"SELECT o.[CompanyId], o.[OrderId], o.[CustomerId], o.[PlacedAt], o.[IsCancelled]
FROM [{{schema}}].[ShopOrders] o
WHERE o.[PlacedAt] >= @since";

        var parameters = new DynamicParameters();
        parameters.Add("since", since, DbType.DateTime2);
        return connection.Query<ShopOrder>(sql, parameters).ToList();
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
        const string sql = @"SELECT l.[CompanyId], l.[OrderId], l.[LineNumber], l.[ProductId], l.[Quantity], l.[UnitPrice]
FROM [{{schema}}].[ShopOrderLines] l
WHERE l.[CompanyId] = @companyId AND l.[OrderId] = @orderId";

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
        const string sql = @"SELECT c.[CustomerId], c.[Name], c.[Email]
FROM [{{schema}}].[ShopCustomers] c
WHERE c.[Email] = @email";

        var parameters = new DynamicParameters();
        parameters.Add("email", email, DbType.AnsiString, size: 200);
        return connection.Query<ShopCustomer>(sql, parameters).ToList();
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
        const string sql = @"SELECT c.[CustomerId] AS [CustomerId], c.[Name] AS [Name]
FROM [{{schema}}].[ShopCustomers] c";

        return connection.Query(sql).ToList();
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
        const string sql = @"SELECT p.[ProductId], p.[ProductName], p.[Sku], p.[UnitPrice], p.[IsDiscontinued]
FROM [{{schema}}].[ShopProducts] p
WHERE p.[UnitPrice] > @minPrice";

        var parameters = new DynamicParameters();
        parameters.Add("minPrice", minPrice, DbType.Decimal, precision: 38, scale: 10);
        return connection.Query<ShopProduct>(sql, parameters).ToList();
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
        const string sql = @"SELECT p.[ProductId], p.[ProductName], p.[Sku], p.[UnitPrice], p.[IsDiscontinued]
FROM [{{schema}}].[ShopProducts] p
WHERE p.[IsDiscontinued] = 1 AND p.[UnitPrice] <= @maxPrice";

        var parameters = new DynamicParameters();
        parameters.Add("maxPrice", maxPrice, DbType.Decimal, precision: 38, scale: 10);
        return connection.Query<ShopProduct>(sql, parameters).ToList();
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
    "The named query 'ShopProduct.Clearance' is not defined in the supplied mapping, so its HQL is unknown. I assumed it selects discontinued products priced at or below the limit: IsDiscontinued = 1 AND UnitPrice <= @maxPrice. This is a guess; if the real definition differs, this one query will return different rows.",
    "Shop.Infrastructure.EncryptedStringType (used for ShopCustomer.Email) is not supplied. I assumed the Email column holds plain text, so the Email property is read as-is and the email parameter is compared directly with the column. If the type really encrypts or decrypts, the Email values and the FindCustomerByEmail results will differ from the NHibernate ones.",
    "The 'tenant' filter on ShopOrder is defined but never enabled in the repository code, so I assumed it is not enabled on the session and added no CompanyId condition to FindOrdersSince.",
    "The email parameter is sent as AnsiString (size 200) to match the VARCHAR(200) column. Matching stays case-insensitive through the column collation.",
    "The DateTime parameter 'since' is sent as DbType.DateTime2, so its precision is not reduced to the datetime rounding of 3.33 ms. This matches the DATETIME2(3) column. DateTime values read back have Kind Unspecified.",
    "Decimal parameters are sent as DECIMAL(38,10) so that no rounding of the compared value occurs. Comparisons against DECIMAL(18,4) columns are exact.",
    "Each query class is named <Method>Query, because a C# class cannot contain a member with its own name. The method names and parameter names are unchanged.",
    "NHibernate mapping details (virtual members, Equals/GetHashCode overrides based on the composite keys) are not needed by Dapper, so the entities are plain POCOs. String properties default to string.Empty because nullable reference types are enabled.",
    "The SQL lists the columns explicitly and uses the schema placeholder in every table reference. FindCustomerNames returns CustomerId and Name via connection.Query (dynamic rows)."
  ]
}
```