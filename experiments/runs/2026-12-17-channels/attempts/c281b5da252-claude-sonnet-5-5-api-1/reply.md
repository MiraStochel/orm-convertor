FILE: Shop.cs | CSharpEntity
```csharp
using System;

namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = "";
    public string Email { get; set; } = "";
}

public class ShopProduct
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = "";
    public string Sku { get; set; } = "";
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
        const string sql = @"SELECT o.[CompanyId], o.[OrderId], o.[CustomerId], o.[PlacedAt], o.[IsCancelled]
FROM [{{schema}}].[ShopOrders] o
WHERE o.[PlacedAt] >= @since";

        // NHibernate's DateTime type has second precision: fractional seconds are dropped.
        var truncated = new DateTime(since.Ticks - (since.Ticks % TimeSpan.TicksPerSecond), since.Kind);

        var parameters = new DynamicParameters();
        parameters.Add("since", truncated, DbType.DateTime2);
        return connection.Query<ShopOrder>(sql, parameters).ToList();
    }
}
```

FILE: FindOrderLines.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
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
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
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
        parameters.Add("email", new DbString { Value = email, IsAnsi = true, IsFixedLength = false, Length = 200 });
        return connection.Query<ShopCustomer>(sql, parameters).ToList();
    }
}
```

FILE: FindCustomerNames.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindCustomerNamesQuery
{
    public static List<dynamic> FindCustomerNames(IDbConnection connection)
    {
        const string sql = @"SELECT c.[CustomerId] AS CustomerId, c.[Name] AS Name
FROM [{{schema}}].[ShopCustomers] c";

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

FILE: FindProductsAbovePrice.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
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
        parameters.Add("minPrice", minPrice, DbType.Decimal, ParameterDirection.Input, null, (byte)18, (byte)4);
        return connection.Query<ShopProduct>(sql, parameters).ToList();
    }
}
```

FILE: FindClearanceProducts.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindClearanceProductsQuery
{
    public static List<ShopProduct> FindClearanceProducts(IDbConnection connection, decimal maxPrice)
    {
        // The named query "ShopProduct.Clearance" is not part of the input; this text is an assumption (see report).
        const string sql = @"SELECT p.[ProductId], p.[ProductName], p.[Sku], p.[UnitPrice], p.[IsDiscontinued]
FROM [{{schema}}].[ShopProducts] p
WHERE p.[IsDiscontinued] = 1 AND p.[UnitPrice] <= @maxPrice";

        var parameters = new DynamicParameters();
        parameters.Add("maxPrice", maxPrice, DbType.Decimal, ParameterDirection.Input, null, (byte)18, (byte)4);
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
    "The named query 'ShopProduct.Clearance' is not defined in the input, so its HQL/SQL is unknown. I assumed it returns discontinued products with UnitPrice <= maxPrice (IsDiscontinued = 1 AND UnitPrice <= @maxPrice). This is a guess and may differ from the real definition.",
    "ShopCustomer.Email uses the custom NHibernate type Shop.Infrastructure.EncryptedStringType, whose code is not in the input. I assumed the stored column value equals the plain string, so I read and compare it without encryption or decryption. If the real type encrypts or decrypts, the Email results of FindCustomerByEmail will differ. The Email parameter is sent as ANSI varchar(200) to match the VARCHAR column.",
    "The NHibernate filter 'tenant' (CompanyId = :companyId) on ShopOrder is defined in the mapping, but nothing in the input enables it and FindOrdersSince has no company parameter. I assumed it is not enabled, so FindOrdersSince applies no CompanyId condition. FindOrderLines filters by companyId explicitly, as the source does; ShopOrderLine has no filter.",
    "NHibernate's DateTime type (type=\"DateTime\", not Timestamp) has second precision. I therefore truncate the 'since' parameter to whole seconds before comparing, to match the NHibernate behaviour. The value is sent as DateTime2 so that SQL Server does not round it to datetime's 3.33 ms resolution. I am not fully certain that NHibernate 5.7 truncates rather than keeping the milliseconds.",
    "Decimal parameters are sent with explicit precision 18 and scale 4 to match DECIMAL(18,4), and no rounding is applied beyond that.",
    "The 'virtual' modifiers on the entity properties are dropped because Dapper does not need them. Equals and GetHashCode are kept. Non-nullable string properties are initialised to an empty string to satisfy nullable reference types.",
    "FindCustomerNames returns List<dynamic> with the columns CustomerId and Name. Every query selects explicit column lists, and the table names use the {{schema}} placeholder.",
    "Each query is a separate file with its own static class named <Method>Query. The entity classes are all in one file, Shop.cs."
  ]
}
```