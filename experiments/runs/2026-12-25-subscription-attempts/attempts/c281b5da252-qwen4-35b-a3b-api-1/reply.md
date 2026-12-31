FILE: Shop.cs | CSharpEntity

```csharp
using System;

namespace Shop;

/// <summary>
/// Maps to {{schema}}.ShopCustomers
/// (CustomerId INT PK, Name NVARCHAR(100), Email VARCHAR(200)).
/// </summary>
public class ShopCustomer
{
    public int CustomerId { get; set; }

    public string Name { get; set; } = null!;

    public string Email { get; set; } = null!;
}

/// <summary>
/// Maps to {{schema}}.ShopProducts
/// (ProductId INT PK, ProductName NVARCHAR(100), Sku VARCHAR(32),
///  UnitPrice DECIMAL(18,4), IsDiscontinued BIT).
/// </summary>
public class ShopProduct
{
    public int ProductId { get; set; }

    public string ProductName { get; set; } = null!;

    public string Sku { get; set; } = null!;

    public decimal UnitPrice { get; set; }

    public bool IsDiscontinued { get; set; }
}

/// <summary>
/// Maps to {{schema}}.ShopOrders, composite key (CompanyId, OrderId).
/// </summary>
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

/// <summary>
/// Maps to {{schema}}.ShopOrderLines, composite key (CompanyId, OrderId, LineNumber).
/// </summary>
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
    // from ShopOrder o where o.PlacedAt >= :since  ->  {{schema}}.ShopOrders
    private const string Sql = @"
SELECT CompanyId, OrderId, CustomerId, PlacedAt, IsCancelled
  FROM {{schema}}.ShopOrders
 WHERE PlacedAt >= @since";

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
    // from ShopOrderLine l where l.CompanyId = :companyId and l.OrderId = :orderId  ->  {{schema}}.ShopOrderLines
    private const string Sql = @"
SELECT CompanyId, OrderId, LineNumber, ProductId, Quantity, UnitPrice
  FROM {{schema}}.ShopOrderLines
 WHERE CompanyId = @companyId
   AND OrderId = @orderId";

    public static List<ShopOrderLine> FindOrderLines(IDbConnection connection, int companyId, int orderId)
        => connection.Query<ShopOrderLine>(Sql, new { companyId, orderId }).ToList();
}
```

FILE: FindCustomerByEmail.cs | CSharpQuery

```csharp
using System.Data;
using System.Collections.Generic;
using System.Linq;

using Dapper;

namespace Shop;

public static class FindCustomerByEmailQuery
{
    // from ShopCustomer c where c.Email = :email  ->  {{schema}}.ShopCustomers
    private const string Sql = @"
SELECT CustomerId, Name, Email
  FROM {{schema}}.ShopCustomers
 WHERE Email = @email";

    public static List<ShopCustomer> FindCustomerByEmail(IDbConnection connection, string email)
        => connection.Query<ShopCustomer>(Sql, new { email }).ToList();
}
```

FILE: FindCustomerNames.cs | CSharpQuery

```csharp
using System.Data;
using System.Collections.Generic;
using System.Linq;

using Dapper;

namespace Shop;

public static class FindCustomerNamesQuery
{
    // select c.CustomerId, c.Name from ShopCustomer c  ->  {{schema}}.ShopCustomers
    private const string Sql = @"
SELECT CustomerId, Name
  FROM {{schema}}.ShopCustomers";

    public static List<dynamic> FindCustomerNames(IDbConnection connection)
        => connection.Query<dynamic>(Sql).ToList();
}
```

FILE: FindProductsAbovePrice.cs | CSharpQuery

```csharp
using System.Data;
using System.Collections.Generic;
using System.Linq;

using Dapper;

namespace Shop;

public static class FindProductsAbovePriceQuery
{
    // from ShopProduct p where p.UnitPrice > :minPrice  ->  {{schema}}.ShopProducts
    private const string Sql = @"
SELECT ProductId, ProductName, Sku, UnitPrice, IsDiscontinued
  FROM {{schema}}.ShopProducts
 WHERE UnitPrice > @minPrice";

    public static List<ShopProduct> FindProductsAbovePrice(IDbConnection connection, decimal minPrice)
        => connection.Query<ShopProduct>(Sql, new { minPrice }).ToList();
}
```

FILE: FindClearanceProducts.cs | CSharpQuery

```csharp
using System.Data;
using System.Collections.Generic;
using System.Linq;

using Dapper;

namespace Shop;

public static class FindClearanceProductsQuery
{
    // named query "ShopProduct.Clearance" (not defined in the input)  ->  {{schema}}.ShopProducts
    private const string Sql = @"
SELECT ProductId, ProductName, Sku, UnitPrice, IsDiscontinued
  FROM {{schema}}.ShopProducts
 WHERE UnitPrice <= @maxPrice";

    public static List<ShopProduct> FindClearanceProducts(IDbConnection connection, decimal maxPrice)
        => connection.Query<ShopProduct>(Sql, new { maxPrice }).ToList();
}
```

REPORT:

```json
{
  "model": "Qwen3.7-Max (Qwen assistant identity; the conversation itself carried no explicit system-supplied model name, so this is the identity I operate under here)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The custom column type Shop.Infrastructure.EncryptedStringType on ShopCustomers.Email has no counterpart in Dapper (no type handler is registered and the assembly is not available), so Email is mapped as a plain string read directly from the Email column; the stored value is assumed to be the plain text that the entity exposes.",
    "The named query 'ShopProduct.Clearance' is not defined anywhere in the input (the .hbm.xml contains no <query>/<sql-query> element). It was reconstructed as SELECT of all mapped ShopProducts columns FROM {{schema}}.ShopProducts WHERE UnitPrice <= @maxPrice - the price bound implied by its single parameter maxPrice, mirroring FindProductsAbovePrice's 'UnitPrice > :minPrice'. No IsDiscontinued criterion was added because none is stated in the input.",
    "All query files are compiled into one assembly, so each query lives in its own uniquely named public static class (FindOrdersSinceQuery, FindOrderLinesQuery, FindCustomerByEmailQuery, FindCustomerNamesQuery, FindProductsAbovePriceQuery, FindClearanceProductsQuery); the repository class names (OrderRepository, CustomerRepository, ProductRepository) are not reused because they would collide, and only the method names and parameter names are kept as in the input.",
    "No ORDER BY was added to any query, since no source HQL or named query carries an explicit ordering; rows are returned in whatever order SQL Server produces, as in the NHibernate source.",
    "The 'tenant' filter definition is not enabled by any source method (Hibernate filters are opt-in), so no CompanyId predicate was added beyond the one FindOrderLines states explicitly.",
    "FindCustomerNames returns List<dynamic> with the columns CustomerId and Name, as the caller's contract requires, although the source method declared IList<object[]>; Dapper's Query<dynamic> yields DapperRow instances that expose those column names.",
    "Every table reference is qualified with the {{schema}} placeholder, written verbatim in the SQL text; nothing is created, altered or dropped.",
    "The 'virtual' modifiers were dropped (Dapper entities are plain POCOs), the Equals/GetHashCode overrides on ShopOrder and ShopOrderLine were kept unchanged, and non-nullable string properties are initialised with 'null!;' so the file compiles cleanly under nullable reference types.",
    "Parameters are bound as anonymous objects with the source parameter names (since, companyId, orderId, email, minPrice, maxPrice) against T-SQL '@name' placeholders; Dapper matches them case-insensitively and strips the '@'.",
    "Each query file lists using directives for System, System.Collections.Generic, System.Data, System.Linq and Dapper even though the caller also supplies System, System.Collections.Generic and System.Linq as implicit usings; the file-level directives are treated as redundant-but-harmless so the file compiles standalone.",
    "Dapper's default settings are assumed (no type handlers, no type maps, MatchNamesWithUnderscores = false, CommandType.Text, 120 s command timeout taken from the connection); the code registers nothing and changes nothing."
  ]
}
```