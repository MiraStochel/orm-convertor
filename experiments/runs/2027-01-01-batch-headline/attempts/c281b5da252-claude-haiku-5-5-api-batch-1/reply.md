FILE: ShopCustomer.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopCustomers", Schema = "{{schema}}")]
public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = string.Empty;

    // The source mapped Email with Shop.Infrastructure.EncryptedStringType,
    // which is not supplied and is therefore not applied here.
    public string Email { get; set; } = string.Empty;
}
```

FILE: ShopProduct.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopProducts", Schema = "{{schema}}")]
public class ShopProduct
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public bool IsDiscontinued { get; set; }
}
```

FILE: ShopOrder.cs | CSharpEntity
```csharp
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopOrders", Schema = "{{schema}}")]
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

FILE: ShopOrderLine.cs | CSharpEntity
```csharp
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopOrderLines", Schema = "{{schema}}")]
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
using System.Linq;
using Dapper;

namespace Shop;

public static class FindOrdersSinceQuery
{
    private const string Sql = """
        SELECT [CompanyId], [OrderId], [CustomerId], [PlacedAt], [IsCancelled]
        FROM [{{schema}}].[ShopOrders]
        WHERE [PlacedAt] >= @since
        ORDER BY [CompanyId], [OrderId]
        """;

    public static List<ShopOrder> FindOrdersSince(IDbConnection connection, DateTime since)
        => connection.Query<ShopOrder>(Sql, new { since }).ToList();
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
    private const string Sql = """
        SELECT [CompanyId], [OrderId], [LineNumber], [ProductId], [Quantity], [UnitPrice]
        FROM [{{schema}}].[ShopOrderLines]
        WHERE [CompanyId] = @companyId AND [OrderId] = @orderId
        ORDER BY [LineNumber]
        """;

    public static List<ShopOrderLine> FindOrderLines(IDbConnection connection, int companyId, int orderId)
        => connection.Query<ShopOrderLine>(Sql, new { companyId, orderId }).ToList();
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
    private const string Sql = """
        SELECT [CustomerId], [Name], [Email]
        FROM [{{schema}}].[ShopCustomers]
        WHERE [Email] = @email
        ORDER BY [CustomerId]
        """;

    public static List<ShopCustomer> FindCustomerByEmail(IDbConnection connection, string email)
        => connection.Query<ShopCustomer>(Sql, new { email }).ToList();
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
    private const string Sql = """
        SELECT [CustomerId], [Name]
        FROM [{{schema}}].[ShopCustomers]
        ORDER BY [CustomerId]
        """;

    public static List<dynamic> FindCustomerNames(IDbConnection connection)
        => connection.Query(Sql).ToList();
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
    private const string Sql = """
        SELECT [ProductId], [ProductName], [Sku], [UnitPrice], [IsDiscontinued]
        FROM [{{schema}}].[ShopProducts]
        WHERE [UnitPrice] > @minPrice
        ORDER BY [ProductId]
        """;

    public static List<ShopProduct> FindProductsAbovePrice(IDbConnection connection, decimal minPrice)
        => connection.Query<ShopProduct>(Sql, new { minPrice }).ToList();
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
    // Assumed body of the named query "ShopProduct.Clearance", which is not supplied.
    private const string Sql = """
        SELECT [ProductId], [ProductName], [Sku], [UnitPrice], [IsDiscontinued]
        FROM [{{schema}}].[ShopProducts]
        WHERE [IsDiscontinued] = 1 AND [UnitPrice] <= @maxPrice
        ORDER BY [ProductId]
        """;

    public static List<ShopProduct> FindClearanceProducts(IDbConnection connection, decimal maxPrice)
        => connection.Query<ShopProduct>(Sql, new { maxPrice }).ToList();
}
```

REPORT:

```json
{
  "model": "Claude, an Anthropic model (exact version name not reliably known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity classes map one class per file; Table attributes carry the schema {{schema}} for documentation only, since Dapper does not read them. Equals and GetHashCode overrides of ShopOrder and ShopOrderLine are kept. Non-nullable string properties are initialised to string.Empty to avoid nullable warnings.",
    "Email was mapped with Shop.Infrastructure.EncryptedStringType, whose source is not supplied. Email is read and compared exactly as stored. If that type encrypts or transforms values, FindCustomerByEmail and the Email column will not reproduce the NHibernate rows; this cannot be resolved from the input.",
    "The named query ShopProduct.Clearance is defined outside the input and its HQL/SQL is unknown. I assumed it selects discontinued products (IsDiscontinued = 1) whose UnitPrice is less than or equal to maxPrice. If the real definition differs, FindClearanceProducts is wrong.",
    "The filter 'tenant' (CompanyId = :companyId) is defined but, in the supplied code, never enabled on the session. No CompanyId filter is applied to FindOrdersSince or FindCustomerByEmail; FindOrderLines filters by its explicit companyId parameter only.",
    "The HQL queries have no ORDER BY. I added ORDER BY on the primary key (or LineNumber for FindOrderLines) so that the Dapper results are deterministic; the source order is unspecified.",
    "The Sku column is VARCHAR and the AnsiString mapping is read as a plain string; the String mappings of NVARCHAR columns are read as string.",
    "Parameter binding: DateTime and decimal parameters are passed as supplied by Dapper (SqlClient inference). NHibernate's own binding of DateTime (datetime, about 3.33 ms granularity) and of decimal (scale 5 by default) could differ for arguments with sub-millisecond or more than five decimal places; I assumed the test arguments avoid those cases.",
    "String parameters are passed as Dapper's default NVARCHAR; comparison with the VARCHAR(200) Email column follows SQL Server's precedence rules under SQL_Latin1_General_CP1_CI_AS.",
    "FindCustomerNames returns List<dynamic> via Query(sql), so the rows expose CustomerId and Name as dynamic members.",
    "Dapper maps columns to properties by case-insensitive name with MatchNamesWithUnderscores false, so the SQL column names match the property names exactly.",
    "Composite keys are not annotated with Key attributes; Dapper does not require them.",
    "Query classes are named <MethodName>Query to keep one public static class per file; the public static method has the source method's name, as required.",
    "No command timeout, transaction or connection handling is written into the translation; these belong to the caller's environment."
  ]
}
```