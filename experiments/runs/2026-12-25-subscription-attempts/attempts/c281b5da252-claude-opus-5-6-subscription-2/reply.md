FILE: ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = string.Empty;

    // The input maps this column through Shop.Infrastructure.EncryptedStringType, whose source is not
    // part of the input. This property holds the raw column value; no decryption is applied.
    public string Email { get; set; } = string.Empty;
}
```

FILE: ShopProduct.cs | CSharpEntity
```csharp
namespace Shop;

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
using System.Data;
using Dapper;

namespace Shop;

public static class FindOrdersSinceQuery
{
    // The mapping's "tenant" filter (CompanyId = :companyId) is not applied: the input never enables it.
    private const string Sql = """
        SELECT o.[CompanyId], o.[OrderId], o.[CustomerId], o.[PlacedAt], o.[IsCancelled]
        FROM [{{schema}}].[ShopOrders] AS o
        WHERE o.[PlacedAt] >= @since
        """;

    public static List<ShopOrder> FindOrdersSince(IDbConnection connection, DateTime since)
    {
        // Sent as datetime2; the default datetime would round the value to 1/300 of a second.
        var parameters = new DynamicParameters();
        parameters.Add("since", since, DbType.DateTime2);

        return connection.Query<ShopOrder>(Sql, parameters).ToList();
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
using System.Data;
using Dapper;

namespace Shop;

public static class FindCustomerByEmailQuery
{
    // The input converts both the parameter and the column through EncryptedStringType, whose source is
    // missing. Here the parameter is compared with the stored column value as it is.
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

FILE: FindCustomerNames.cs | CSharpQuery
```csharp
using System.Data;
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
using System.Data;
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
using System.Data;
using Dapper;

namespace Shop;

public static class FindClearanceProductsQuery
{
    // GUESS: the text of the named query "ShopProduct.Clearance" is not part of the input. This predicate
    // is inferred from the query name, the parameter name and the columns; check it against the original.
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
    "The interface supplied the user's email address; it was not used in the translation.",
    "The interface supplied environment details (working directory, platform, shell, OS version, current date, model name) and general agent instructions; only the model name was used, for this report."
  ],
  "assumptions": [
    "UNRESOLVED - FindClearanceProducts: the named query 'ShopProduct.Clearance' is called in ProductRepository.cs, but its definition is in none of the input files. The predicate 'IsDiscontinued = 1 AND UnitPrice <= @maxPrice' is a guess from the query name, the parameter name and the columns. The real query may use another condition, '<' instead of '<=', or an ordering. Replace the SQL with the original definition before relying on this method.",
    "UNRESOLVED - ShopCustomer.Email: the mapping uses Shop.Infrastructure.EncryptedStringType, whose source, algorithm and key are not in the input. No encryption was invented: FindCustomerByEmail compares the parameter with the stored value as it is, and Email returns the raw column value. If the column holds ciphertext, the method will not find a customer by plaintext email and Email will contain ciphertext; the conversion of that type must then be added to the parameter and to the result.",
    "UNRESOLVED - tenant filter: the mapping attaches the filter 'tenant' (CompanyId = :companyId) to ShopOrder. NHibernate filters are off until a session enables them, and no input file does so, so FindOrdersSince applies no filter and returns orders of all companies. If the application enables the filter where it opens the session, the source returns only one company's orders, and this method needs the additional condition and a companyId value, for which the prescribed signature has no parameter.",
    "The filter is attached only to ShopOrder in the mapping, so it would not affect FindOrderLines in any case.",
    "The parameter 'since' is sent as DbType.DateTime2, on the assumption that the source uses an NHibernate dialect for SQL Server 2008 or later with its default settings, which sends DateTime values as datetime2.",
    "The parameter 'email' is sent as an ANSI string to match the VARCHAR(200) column; the SQL type that EncryptedStringType declares is unknown.",
    "None of the visible source queries has an ORDER BY, so none was added; row order is unspecified, as in the source.",
    "The 'virtual' modifiers, needed only for NHibernate proxies, were dropped. The Equals and GetHashCode overrides of ShopOrder and ShopOrderLine were kept. Non-nullable string properties are initialized with string.Empty to avoid nullable warnings.",
    "Each query class is named after its method with the suffix 'Query', because a C# class cannot contain a method with its own name.",
    "The code was not compiled or run."
  ]
}
```