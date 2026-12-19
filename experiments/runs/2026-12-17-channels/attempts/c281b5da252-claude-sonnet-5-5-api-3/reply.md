FILE: Shop.cs | CSharpEntity
```csharp
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopCustomers", Schema = "{{schema}}")]
public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = "";
    public string Email { get; set; } = "";
}

[Table("ShopProducts", Schema = "{{schema}}")]
public class ShopProduct
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = "";
    public string Sku { get; set; } = "";
    public decimal UnitPrice { get; set; }
    public bool IsDiscontinued { get; set; }
}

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
    public static List<ShopOrder> FindOrdersSince(IDbConnection connection, DateTime since)
    {
        const string sql = @"
SELECT o.[CompanyId], o.[OrderId], o.[CustomerId],
       DATEADD(MILLISECOND, -DATEPART(MILLISECOND, o.[PlacedAt]), o.[PlacedAt]) AS [PlacedAt],
       o.[IsCancelled]
FROM [{{schema}}].[ShopOrders] o
WHERE o.[PlacedAt] >= @since";

        // NHibernate's DateTime type works at whole-second precision.
        var truncated = new DateTime(since.Ticks - since.Ticks % TimeSpan.TicksPerSecond, since.Kind);
        var parameters = new DynamicParameters();
        parameters.Add("since", truncated, DbType.DateTime2);
        return connection.Query<ShopOrder>(sql, parameters).ToList();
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
    public static List<ShopOrderLine> FindOrderLines(IDbConnection connection, int companyId, int orderId)
    {
        const string sql = @"
SELECT l.[CompanyId], l.[OrderId], l.[LineNumber], l.[ProductId], l.[Quantity], l.[UnitPrice]
FROM [{{schema}}].[ShopOrderLines] l
WHERE l.[CompanyId] = @companyId AND l.[OrderId] = @orderId";

        return connection.Query<ShopOrderLine>(sql, new { companyId, orderId }).ToList();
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
        const string sql = @"
SELECT c.[CustomerId], c.[Name], c.[Email]
FROM [{{schema}}].[ShopCustomers] c
WHERE c.[Email] = @email";

        var parameters = new DynamicParameters();
        parameters.Add("email", new DbString { Value = email, IsAnsi = true, IsFixedLength = false, Length = 200 });
        return connection.Query<ShopCustomer>(sql, parameters).ToList();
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
        const string sql = @"
SELECT c.[CustomerId] AS [CustomerId], c.[Name] AS [Name]
FROM [{{schema}}].[ShopCustomers] c";

        return connection.Query(sql).ToList();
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
    public static List<ShopProduct> FindProductsAbovePrice(IDbConnection connection, decimal minPrice)
    {
        const string sql = @"
SELECT p.[ProductId], p.[ProductName], p.[Sku], p.[UnitPrice], p.[IsDiscontinued]
FROM [{{schema}}].[ShopProducts] p
WHERE p.[UnitPrice] > @minPrice";

        return connection.Query<ShopProduct>(sql, new { minPrice }).ToList();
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
    public static List<ShopProduct> FindClearanceProducts(IDbConnection connection, decimal maxPrice)
    {
        const string sql = @"
SELECT p.[ProductId], p.[ProductName], p.[Sku], p.[UnitPrice], p.[IsDiscontinued]
FROM [{{schema}}].[ShopProducts] p
WHERE p.[UnitPrice] <= @maxPrice";

        return connection.Query<ShopProduct>(sql, new { maxPrice }).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude (Anthropic); exact version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The named query 'ShopProduct.Clearance' is not defined in the input; the mapping file contains no <query> element. I guessed its body as 'from ShopProduct p where p.UnitPrice <= :maxPrice' (no IsDiscontinued condition). If the real query differs, FindClearanceProducts will return different rows.",
    "ShopCustomer.Email uses the custom NHibernate type Shop.Infrastructure.EncryptedStringType, whose source is not given. I could not reproduce any encryption or decryption, so I assumed the column holds plain text and that the type is transparent. Email is mapped as a plain string and compared as VARCHAR(200) via DbString with IsAnsi=true. If the stored values are really encrypted, FindCustomerByEmail and the Email values will differ from the NHibernate results.",
    "The NHibernate filter 'tenant' (CompanyId = :companyId) on ShopOrder is only applied if a session enables it. The repository never enables it and FindOrdersSince has no companyId parameter, so I assumed it is not enabled and added no CompanyId condition.",
    "NHibernate's 'DateTime' type works at whole-second precision (it truncates milliseconds on read and on parameter binding, as I recall), while the column is DATETIME2(3). To return the same values I truncate PlacedAt to whole seconds in SQL (DATEADD/DATEPART) and truncate the 'since' parameter to whole seconds in C#. The parameter is sent as DbType.DateTime2 so Dapper does not use the rounding legacy datetime type. If NHibernate did not truncate, PlacedAt values with milliseconds would differ.",
    "Dapper has no mapping files. The hbm.xml is expressed as [Table(Name, Schema = \"{{schema}}\")] attributes on the entities, and all SQL names tables as [{{schema}}].[Table]. Composite keys are not annotated because Dapper does not need them.",
    "The 'virtual' modifiers were dropped, and string properties default to \"\" for nullable-reference-type compliance. Equals/GetHashCode overrides of ShopOrder and ShopOrderLine are kept unchanged.",
    "Each query is a static class named <Method>Query holding the static method named after the source method. All SQL selects explicit column names, so the column-to-property mapping is by name. FindCustomerNames returns List<dynamic> via connection.Query(sql).ToList() with the columns CustomerId and Name.",
    "Decimal parameters are passed as plain decimals (the columns are DECIMAL(18,4)); string comparisons on NVARCHAR/VARCHAR columns rely on the database's default collation, as in the NHibernate version."
  ]
}
```