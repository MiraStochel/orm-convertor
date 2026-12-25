FILE: ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = null!;

    // The source maps this column through Shop.Infrastructure.EncryptedStringType, which is not
    // part of the input. This property holds the column value exactly as it is stored.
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

FILE: FindOrdersSinceQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindOrdersSinceQuery
{
    // The mapping attaches the filter "tenant" (CompanyId = :companyId) to ShopOrder. The input never
    // enables it, so it is not applied here: the query returns the orders of all companies.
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

FILE: FindOrderLinesQuery.cs | CSharpQuery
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

FILE: FindCustomerByEmailQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindCustomerByEmailQuery
{
    // UNVERIFIED: the source converts Email, both the parameter and the value read, through
    // Shop.Infrastructure.EncryptedStringType, which is not part of the input. No conversion happens
    // here: the parameter is compared with the stored value, and Email is returned as stored.
    private const string Sql = """
        SELECT c.[CustomerId], c.[Name], c.[Email]
        FROM [{{schema}}].[ShopCustomers] AS c
        WHERE c.[Email] = @email
        """;

    public static List<ShopCustomer> FindCustomerByEmail(IDbConnection connection, string email)
        => connection.Query<ShopCustomer>(
            Sql,
            new { email = new DbString { Value = email, IsAnsi = true } }).ToList();
}
```

FILE: FindCustomerNamesQuery.cs | CSharpQuery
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

FILE: FindProductsAbovePriceQuery.cs | CSharpQuery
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

FILE: FindClearanceProductsQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindClearanceProductsQuery
{
    // UNVERIFIED: the text of the named query "ShopProduct.Clearance" is not part of the input.
    // This WHERE clause is a guess from the names of the query, its parameter and the columns;
    // replace it with the condition of the real named query.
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
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied a system prompt (Claude Agent SDK) with environment details: working directory, platform, shell, OS version, current date, model name, and general instructions on time estimates and file handling. None of it was used for the translation, except the model name for this report.",
    "The interface supplied the user's email address as automatic context. It was not used."
  ],
  "assumptions": [
    "UNRESOLVED - FindClearanceProducts: the named query 'ShopProduct.Clearance' is called in ProductRepository.cs, but its text is in none of the input files. The condition 'IsDiscontinued = 1 AND UnitPrice <= @maxPrice' is a guess from the names of the query, the parameter and the columns. The real query may use other conditions, '<' instead of '<=', or an ordering. Check it against the real definition before relying on this method.",
    "UNRESOLVED - FindCustomerByEmail and ShopCustomer.Email: the mapping converts Email through Shop.Infrastructure.EncryptedStringType, whose source is not in the input, so its algorithm, key and parameter type are unknown. The translation does no conversion: it compares the parameter with the stored column value and returns Email as stored. If the type really encrypts, a plaintext email will normally find no row, and any Email returned will be the stored ciphertext. To be equivalent, the method must convert the parameter before the query and Email after it, with the logic of the original type.",
    "The email parameter is sent as varchar (DbString with IsAnsi = true) to match the VARCHAR(200) column. The parameter type the original user type declares is unknown.",
    "FindOrdersSince: the mapping attaches the filter 'tenant' (CompanyId = :companyId) to ShopOrder, but NHibernate applies a filter only when the session enables it, and no input file calls EnableFilter. The filter is therefore not applied and the method returns the orders of all companies. If the application enables the filter elsewhere, for example where it opens the session, this method lacks the tenant restriction and needs 'AND o.[CompanyId] = @companyId' with an additional parameter, which the prescribed signature does not have.",
    "The parameter 'since' is sent as datetime2, on the assumption that the source runs with a SQL Server 2008 or later dialect and without sql_types.keep_datetime, where NHibernate 5 uses datetime2. Dapper's default would lead to datetime, which rounds to 1/300 of a second and can change which rows match.",
    "No query of the input whose text is known has an ORDER BY, so none was added and the row order is undefined, as in the source.",
    "The virtual modifiers were dropped because Dapper needs no proxies. The Equals and GetHashCode overrides of ShopOrder and ShopOrderLine were kept.",
    "String properties are non-nullable and initialised with null!, because their columns are NOT NULL.",
    "Each query method stands in a static class named after the method with the suffix 'Query', because a C# method cannot have the name of its enclosing class.",
    "Nothing was compiled or run; the translation was written from the message and general knowledge only."
  ]
}
```