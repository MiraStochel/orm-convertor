FILE: Shop/ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = null!;
    public string Email { get; set; } = null!;
}
```

FILE: Shop/ShopProduct.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopProduct
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = null!;
    public string Sku { get; set; } = null!;
    public decimal UnitPrice { get; set; }
    public bool IsDiscontinued { get; set; }
}
```

FILE: Shop/ShopOrder.cs | CSharpEntity
```csharp
namespace Shop;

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
```

FILE: Shop/ShopOrderLine.cs | CSharpEntity
```csharp
namespace Shop;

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

FILE: Shop/Queries/FindOrdersSince.cs | CSharpQuery
```csharp
using Dapper;
using System.Collections.Generic;
using System.Data;

namespace Shop;

public static class FindOrdersSince
{
    public static List<ShopOrder> MethodName(IDbConnection connection, DateTime since)
    {
        const string sql = @"
            SELECT [CompanyId], [OrderId], [CustomerId], [PlacedAt], [IsCancelled]
            FROM [{{schema}}].[ShopOrders]
            WHERE [PlacedAt] >= @since";

        return connection.Query<ShopOrder>(sql, new { since }).ToList();
    }
}
```

FILE: Shop/Queries/FindOrderLines.cs | CSharpQuery
```csharp
using Dapper;
using System.Collections.Generic;
using System.Data;

namespace Shop;

public static class FindOrderLines
{
    public static List<ShopOrderLine> MethodName(IDbConnection connection, int companyId, int orderId)
    {
        const string sql = @"
            SELECT [CompanyId], [OrderId], [LineNumber], [ProductId], [Quantity], [UnitPrice]
            FROM [{{schema}}].[ShopOrderLines]
            WHERE [CompanyId] = @companyId AND [OrderId] = @orderId";

        return connection.Query<ShopOrderLine>(sql, new { companyId, orderId }).ToList();
    }
}
```

FILE: Shop/Queries/FindCustomerByEmail.cs | CSharpQuery
```csharp
using Dapper;
using System.Collections.Generic;
using System.Data;

namespace Shop;

public static class FindCustomerByEmail
{
    public static List<ShopCustomer> MethodName(IDbConnection connection, string email)
    {
        const string sql = @"
            SELECT [CustomerId], [Name], [Email]
            FROM [{{schema}}].[ShopCustomers]
            WHERE [Email] = @email";

        return connection.Query<ShopCustomer>(sql, new { email }).ToList();
    }
}
```

FILE: Shop/Queries/FindCustomerNames.cs | CSharpQuery
```csharp
using Dapper;
using System.Collections.Generic;
using System.Data;

namespace Shop;

public static class FindCustomerNames
{
    public static List<dynamic> MethodName(IDbConnection connection)
    {
        const string sql = @"
            SELECT [CustomerId], [Name]
            FROM [{{schema}}].[ShopCustomers]";

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

FILE: Shop/Queries/FindProductsAbovePrice.cs | CSharpQuery
```csharp
using Dapper;
using System.Collections.Generic;
using System.Data;

namespace Shop;

public static class FindProductsAbovePrice
{
    public static List<ShopProduct> MethodName(IDbConnection connection, decimal minPrice)
    {
        const string sql = @"
            SELECT [ProductId], [ProductName], [Sku], [UnitPrice], [IsDiscontinued]
            FROM [{{schema}}].[ShopProducts]
            WHERE [UnitPrice] > @minPrice";

        return connection.Query<ShopProduct>(sql, new { minPrice }).ToList();
    }
}
```

FILE: Shop/Queries/FindClearanceProducts.cs | CSharpQuery
```csharp
using Dapper;
using System.Collections.Generic;
using System.Data;

namespace Shop;

public static class FindClearanceProducts
{
    public static List<ShopProduct> MethodName(IDbConnection connection, decimal maxPrice)
    {
        const string sql = @"
            SELECT [ProductId], [ProductName], [Sku], [UnitPrice], [IsDiscontinued]
            FROM [{{schema}}].[ShopProducts]
            WHERE [IsDiscontinued] = 1 AND [UnitPrice] <= @maxPrice";

        return connection.Query<ShopProduct>(sql, new { maxPrice }).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude 3.5 Sonnet",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The NHibernate HBM mapping for ShopCustomer uses a custom type 'Shop.Infrastructure.EncryptedStringType' for the Email column. Since this custom type is not provided and Dapper maps raw SQL results directly, the translated query simply selects the 'Email' column as NVARCHAR/VARCHAR from the database. The encryption logic is assumed to be handled by the caller or the data type itself in the database context, so no decryption logic is added to the Dapper code.",
    "The HBM mapping for ShopProduct uses type 'AnsiString' for Sku. In the Dapper translation, this maps to the VARCHAR(32) column definition found in the provided CREATE TABLE script.",
    "The named query 'ShopProduct.Clearance' defined implicitly in ProductRepository.cs was not explicitly written as SQL text in the input files. Based on common clearance logic (discounted/discontinued items) and the parameter 'maxPrice', the translation assumes a WHERE clause filtering for discontinued items ('IsDiscontinued = 1') and price less than or equal to maxPrice.",
    "The namespace for entity classes is 'Shop' as indicated by the XML mapping assembly attribute and the input files.",
    "All queries are translated to T-SQL compatible with SQL Server 2022 using the schema placeholder '{{schema}}'.",
    "Dapper's default behavior of returning null for non-nullable columns if no value is found is accepted, though the original NHibernate code likely threw an exception or returned null based on session configuration. The translation maps to the exact column names defined in the CREATE TABLE statements.",
    "The 'tenant' filter defined in ShopOrder was present in the HBM but not used in any of the provided C# repository methods. It has been omitted from the Dapper translations as no corresponding parameter or logic was found in the input code."
  ]
}
```