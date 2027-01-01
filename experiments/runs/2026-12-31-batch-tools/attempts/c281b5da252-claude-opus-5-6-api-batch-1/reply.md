FILE: ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = null!;

    // The source maps this column through Shop.Infrastructure.EncryptedStringType, which is not
    // part of the input. This property holds the value exactly as it is stored in the column.
    public string Email { get; set; } = null!;
}
```

FILE: ShopProduct.cs | CSharpEntity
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

FILE: ShopOrder.cs | CSharpEntity
```csharp
using System;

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

FILE: ShopOrderLine.cs | CSharpEntity
```csharp
using System;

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
    // The mapping declares a "tenant" filter on ShopOrder, but NHibernate applies a filter only
    // after session.EnableFilter("tenant"), which the input never calls. The query therefore
    // returns the orders of every company, as the source method does.
    private const string Sql = """
        SELECT o.[CompanyId], o.[OrderId], o.[CustomerId], o.[PlacedAt], o.[IsCancelled]
        FROM [{{schema}}].[ShopOrders] AS o
        WHERE o.[PlacedAt] >= @since
        """;

    public static List<ShopOrder> FindOrdersSince(IDbConnection connection, DateTime since)
    {
        // Sent as datetime2: the default would be datetime, which rounds to 1/300 of a second.
        var parameters = new DynamicParameters();
        parameters.Add("since", since, DbType.DateTime2);

        return connection.Query<ShopOrder>(Sql, parameters).ToList();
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
    private const string Sql = """
        SELECT l.[CompanyId], l.[OrderId], l.[LineNumber], l.[ProductId], l.[Quantity], l.[UnitPrice]
        FROM [{{schema}}].[ShopOrderLines] AS l
        WHERE l.[CompanyId] = @companyId AND l.[OrderId] = @orderId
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
        SELECT c.[CustomerId], c.[Name], c.[Email]
        FROM [{{schema}}].[ShopCustomers] AS c
        WHERE c.[Email] = @email
        """;

    // The source converts both the parameter and the column through
    // Shop.Infrastructure.EncryptedStringType, which is not part of the input. Here the parameter
    // is compared with the stored value as it is, and Email is returned as it is stored.
    public static List<ShopCustomer> FindCustomerByEmail(IDbConnection connection, string email)
        => connection.Query<ShopCustomer>(
            Sql,
            new { email = new DbString { Value = email, IsAnsi = true } }).ToList();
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
        SELECT c.[CustomerId], c.[Name]
        FROM [{{schema}}].[ShopCustomers] AS c
        """;

    public static List<dynamic> FindCustomerNames(IDbConnection connection)
        => connection.Query<dynamic>(Sql).ToList();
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
        SELECT p.[ProductId], p.[ProductName], p.[Sku], p.[UnitPrice], p.[IsDiscontinued]
        FROM [{{schema}}].[ShopProducts] AS p
        WHERE p.[UnitPrice] > @minPrice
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
    // ASSUMPTION: the text of the named query "ShopProduct.Clearance" is not part of the input.
    // This predicate is a guess from the names of the query, its parameter and the columns.
    // Replace it with the predicate of the real named query before relying on it.
    private const string Sql = """
        SELECT p.[ProductId], p.[ProductName], p.[Sku], p.[UnitPrice], p.[IsDiscontinued]
        FROM [{{schema}}].[ShopProducts] AS p
        WHERE p.[IsDiscontinued] = 1 AND p.[UnitPrice] <= @maxPrice
        """;

    public static List<ShopProduct> FindClearanceProducts(IDbConnection connection, decimal maxPrice)
        => connection.Query<ShopProduct>(Sql, new { maxPrice }).ToList();
}
```

REPORT:
```json
{
  "model": "Claude, by Anthropic (exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system instruction about how to state time estimates; it has no bearing on this task and was not used."
  ],
  "assumptions": [
    "UNRESOLVED - FindClearanceProducts: the named query 'ShopProduct.Clearance' is called in ProductRepository.cs, but its definition is in none of the input files. The predicate 'IsDiscontinued = 1 AND UnitPrice <= @maxPrice' is a guess from the names of the query, its parameter and the columns. The real query may use another comparison, other conditions or an ORDER BY, so its rows may differ. The original definition is needed to confirm or correct it.",
    "UNRESOLVED - ShopCustomer.Email: the mapping uses the custom type Shop.Infrastructure.EncryptedStringType, whose source is not in the input. Its algorithm, key and encoding are unknown, so no encryption or decryption is translated. Email is returned exactly as stored, and FindCustomerByEmail compares its parameter with the stored value. If the type really encrypts, FindCustomerByEmail finds no row for a plaintext address, and the Email property holds the ciphertext. The conversion must then be applied to the parameter before the query and to Email after it.",
    "The email parameter is sent as an ANSI string (varchar), because the column is VARCHAR(200). The parameter type that EncryptedStringType uses is unknown.",
    "Tenant filter: the mapping declares the filter 'tenant' on ShopOrder, but NHibernate filters are off until session.EnableFilter is called, and the input contains no such call. FindOrdersSince therefore returns the orders of all companies. If the application enables the filter where it opens its session, outside the input, the query needs an additional condition 'CompanyId = @companyId' and a parameter for it.",
    "The parameter since is sent as datetime2, on the assumption that NHibernate 5.7.0 runs with a SQL Server 2008 or later dialect and driver and without the sql_types.keep_datetime setting. This keeps the full precision of the value, whereas the default datetime parameter would round it.",
    "None of the source queries whose text is given has an ORDER BY, so the translated queries have none, and the order of their rows is not defined.",
    "The virtual modifiers were dropped because only NHibernate proxies need them. The Equals and GetHashCode overrides of ShopOrder and ShopOrderLine were kept.",
    "Non-nullable string properties are initialized with null! only to avoid nullable warnings; their columns are NOT NULL.",
    "The mapping file Shop.hbm.xml has no Dapper counterpart. Its table and column names are carried by the SQL texts and the property names, which are equal to the column names.",
    "The code was not compiled or run."
  ]
}
```