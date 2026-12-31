FILE: Shop.cs | CSharpEntity
```csharp
using System;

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
        => obj is ShopOrder other
            && other.CompanyId == CompanyId
            && other.OrderId == OrderId;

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
        => obj is ShopOrderLine other
            && other.CompanyId == CompanyId
            && other.OrderId == OrderId
            && other.LineNumber == LineNumber;

    public override int GetHashCode() => HashCode.Combine(CompanyId, OrderId, LineNumber);
}
```

FILE: FindOrdersSince.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindOrdersSinceQuery
{
    public static List<ShopOrder> FindOrdersSince(IDbConnection connection, DateTime since)
    {
        const string sql = """
            SELECT o.[CompanyId], o.[OrderId], o.[CustomerId], o.[PlacedAt], o.[IsCancelled]
            FROM [{{schema}}].[ShopOrders] AS o
            WHERE o.[PlacedAt] >= @since
            """;

        var parameters = new DynamicParameters();
        parameters.Add("since", since, DbType.DateTime2);

        return connection.Query<ShopOrder>(sql, parameters, commandTimeout: 120).ToList();
    }
}
```

FILE: FindOrderLines.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindOrderLinesQuery
{
    public static List<ShopOrderLine> FindOrderLines(
        IDbConnection connection, int companyId, int orderId)
    {
        const string sql = """
            SELECT l.[CompanyId], l.[OrderId], l.[LineNumber],
                   l.[ProductId], l.[Quantity], l.[UnitPrice]
            FROM [{{schema}}].[ShopOrderLines] AS l
            WHERE l.[CompanyId] = @companyId
              AND l.[OrderId] = @orderId
            """;

        return connection.Query<ShopOrderLine>(
            sql, new { companyId, orderId }, commandTimeout: 120).ToList();
    }
}
```

FILE: FindCustomerByEmail.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindCustomerByEmailQuery
{
    public static List<ShopCustomer> FindCustomerByEmail(IDbConnection connection, string email)
    {
        const string sql = """
            SELECT c.[CustomerId], c.[Name], c.[Email]
            FROM [{{schema}}].[ShopCustomers] AS c
            WHERE c.[Email] = @email
            """;

        var parameters = new
        {
            email = new DbString { Value = email, IsAnsi = true, IsFixedLength = false }
        };

        return connection.Query<ShopCustomer>(sql, parameters, commandTimeout: 120).ToList();
    }
}
```

FILE: FindCustomerNames.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindCustomerNamesQuery
{
    public static List<dynamic> FindCustomerNames(IDbConnection connection)
    {
        const string sql = """
            SELECT c.[CustomerId] AS [CustomerId], c.[Name] AS [Name]
            FROM [{{schema}}].[ShopCustomers] AS c
            """;

        return connection.Query<dynamic>(sql, commandTimeout: 120).ToList();
    }
}
```

FILE: FindProductsAbovePrice.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindProductsAbovePriceQuery
{
    public static List<ShopProduct> FindProductsAbovePrice(
        IDbConnection connection, decimal minPrice)
    {
        const string sql = """
            SELECT p.[ProductId], p.[ProductName], p.[Sku], p.[UnitPrice], p.[IsDiscontinued]
            FROM [{{schema}}].[ShopProducts] AS p
            WHERE p.[UnitPrice] > @minPrice
            """;

        return connection.Query<ShopProduct>(
            sql, new { minPrice }, commandTimeout: 120).ToList();
    }
}
```

FILE: FindClearanceProducts.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindClearanceProductsQuery
{
    public static List<ShopProduct> FindClearanceProducts(
        IDbConnection connection, decimal maxPrice)
    {
        const string sql = """
            -- ShopProduct.Clearance
            SELECT p.[ProductId], p.[ProductName], p.[Sku], p.[UnitPrice], p.[IsDiscontinued]
            FROM [{{schema}}].[ShopProducts] AS p
            WHERE p.[IsDiscontinued] = 1
              AND p.[UnitPrice] <= @maxPrice
            """;

        return connection.Query<ShopProduct>(
            sql, new { maxPrice }, commandTimeout: 120).ToList();
    }
}
```

REPORT:
```json
{
  "model": "GPT-6 (Codex, exact build unavailable)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied Codex instructions, a local workspace path and project environment, shell and sandbox settings, prior command approvals, and tool and skill listings. I ignored that context for the translation."
  ],
  "assumptions": [
    "The input omits the implementation of Shop.Infrastructure.EncryptedStringType. FindCustomerByEmail assumes the supplied email is already in the stored VARCHAR representation and returns the stored value directly. If the custom type transforms the parameter or decrypts the result, the matching rows or returned Email values can differ.",
    "The input references ShopProduct.Clearance but omits its definition. I assumed it selects discontinued products with UnitPrice less than or equal to maxPrice. The actual predicate and any ordering are unknown.",
    "I assumed the tenant filter is disabled because the supplied code never enables it and FindOrdersSince receives no companyId. FindOrdersSince therefore includes all companies.",
    "I assumed NHibernate binds since as DateTime2 and preserves fractional seconds. A source configuration that rounds the parameter to SQL Server DATETIME precision can produce different rows near the cutoff.",
    "I used explicit schema-qualified SQL and matching result column names to carry over Shop.hbm.xml. Dapper's default mapping needs no separate mapping file.",
    "I did not compile or run the translation, as requested."
  ]
}
```