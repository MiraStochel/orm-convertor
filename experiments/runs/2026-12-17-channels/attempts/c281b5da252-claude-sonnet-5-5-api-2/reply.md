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
        const string sql = @"
SELECT o.[CompanyId], o.[OrderId], o.[CustomerId], o.[PlacedAt], o.[IsCancelled]
FROM [{{schema}}].[ShopOrders] o
WHERE o.[PlacedAt] >= @since";

        var parameters = new DynamicParameters();
        parameters.Add("since", since, DbType.DateTime);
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

        var emailParameter = new DbString { Value = email, IsAnsi = true, IsFixedLength = false, Length = 200 };
        return connection.Query<ShopCustomer>(sql, new { email = emailParameter }).ToList();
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
SELECT c.[CustomerId] AS CustomerId, c.[Name] AS Name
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

        var parameters = new DynamicParameters();
        parameters.Add("minPrice", minPrice, DbType.Decimal, precision: 19, scale: 5);
        return connection.Query<ShopProduct>(sql, parameters).ToList();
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
        // The named query "ShopProduct.Clearance" is not defined in the input; this is an assumed definition.
        const string sql = @"
SELECT p.[ProductId], p.[ProductName], p.[Sku], p.[UnitPrice], p.[IsDiscontinued]
FROM [{{schema}}].[ShopProducts] p
WHERE p.[UnitPrice] <= @maxPrice";

        var parameters = new DynamicParameters();
        parameters.Add("maxPrice", maxPrice, DbType.Decimal, precision: 19, scale: 5);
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
    "The named query 'ShopProduct.Clearance' is not defined anywhere in the input. I assumed it selects products with UnitPrice <= @maxPrice, with no IsDiscontinued condition and no ordering. If the real definition differs (for example '<' instead of '<=', or an IsDiscontinued = 1 condition), the rows of FindClearanceProducts will differ.",
    "ShopCustomer.Email is mapped with the custom type Shop.Infrastructure.EncryptedStringType, whose code is not in the input. I could not reproduce any encryption or decryption, so I treat the column as plain text. FindCustomerByEmail compares the column with the plain email, and Email is read as stored. If the type really encrypts or decrypts values, this query and the Email property will not match the NHibernate results.",
    "The email parameter is sent as an ANSI string (DbString, varchar(200)) because the column is VARCHAR(200). This avoids an implicit conversion of the column to nvarchar.",
    "The NHibernate filter 'tenant' on ShopOrder is declared in the mapping, but no code enables it. I assumed it is not enabled in the session, so FindOrdersSince applies no CompanyId condition. If it is enabled with a companyId, a 'CompanyId = @companyId' condition would be needed.",
    "NHibernate's DateTime type binds parameters as DbType.DateTime (datetime, rounded to 1/300 s). To get the same comparison, 'since' is sent with DbType.DateTime, not DbType.DateTime2.",
    "NHibernate's Decimal type binds with precision 19 and scale 5 by default. minPrice and maxPrice are sent as DbType.Decimal with precision 19 and scale 5, so the comparison values are not truncated.",
    "Shop.hbm.xml produces no code of its own. The table and column mapping is built into the explicit SQL, with the schema {{schema}} on every table. Dapper needs no mapping attributes, because the property names equal the column names.",
    "Entity properties are not virtual because Dapper needs no proxies. Non-nullable string properties default to an empty string to satisfy nullable reference types. The Equals and GetHashCode overrides are kept from the input.",
    "Each query class is named <Method>Query (for example FindOrdersSinceQuery) because a C# class cannot contain a method with the same name as the class. The static method keeps the source method name.",
    "The three repository classes are not translated one-to-one. Each query is its own file, as the task requires.",
    "FindCustomerNames returns List<dynamic> with the columns CustomerId and Name."
  ]
}
```