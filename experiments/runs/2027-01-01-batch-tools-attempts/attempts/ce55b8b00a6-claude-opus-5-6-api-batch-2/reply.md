FILE: ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = null!;

    // Holds the raw value of the column. The source maps it through
    // Shop.Infrastructure.EncryptedStringType, which is not part of the input.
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
using Dapper;

namespace Shop;

public static class FindOrdersSinceQuery
{
    // INCOMPLETE: this query returns the orders of ALL companies.
    // The mapping declares a "tenant" filter (CompanyId = :companyId) on this table, and the
    // source application most likely enables it where it opens the session. Neither that code
    // nor the company id is part of the input, and the source method has no parameter for it.
    // Once the source of the id is known, add: AND o.[CompanyId] = @companyId
    private const string Sql = """
        SELECT o.[CompanyId], o.[OrderId], o.[CustomerId], o.[PlacedAt], o.[IsCancelled]
        FROM [{{schema}}].[ShopOrders] AS o
        WHERE o.[PlacedAt] >= @since
        """;

    public static List<ShopOrder> FindOrdersSince(IDbConnection connection, DateTime since)
    {
        // Sent as datetime2, as NHibernate does; the default would be datetime, which rounds.
        var parameters = new DynamicParameters();
        parameters.Add("since", since, DbType.DateTime2);

        return connection.Query<ShopOrder>(Sql, parameters).AsList();
    }
}
```

FILE: FindOrderLines.cs | CSharpQuery
```csharp
using System.Collections.Generic;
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
        => connection.Query<ShopOrderLine>(Sql, new { companyId, orderId }).AsList();
}
```

FILE: FindCustomerByEmail.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindCustomerByEmailQuery
{
    // INCOMPLETE: the source converts the parameter and the column through
    // Shop.Infrastructure.EncryptedStringType, which is not part of the input.
    // This query compares and returns the value as it is stored. To complete it, encrypt
    // the parameter before the query and decrypt Email after it with the logic of that type.
    private const string Sql = """
        SELECT c.[CustomerId], c.[Name], c.[Email]
        FROM [{{schema}}].[ShopCustomers] AS c
        WHERE c.[Email] = @email
        """;

    public static List<ShopCustomer> FindCustomerByEmail(IDbConnection connection, string email)
        => connection.Query<ShopCustomer>(
            Sql,
            new { email = new DbString { Value = email, IsAnsi = true } }).AsList();
}
```

FILE: FindCustomerNames.cs | CSharpQuery
```csharp
using System.Collections.Generic;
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
        => connection.Query<dynamic>(Sql).AsList();
}
```

FILE: FindProductsAbovePrice.cs | CSharpQuery
```csharp
using System.Collections.Generic;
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
        => connection.Query<ShopProduct>(Sql, new { minPrice }).AsList();
}
```

FILE: FindClearanceProducts.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindClearanceProductsQuery
{
    // GUESSED: the text of the named query "ShopProduct.Clearance" is not part of the input.
    // The same predicate with "<=" was checked and returned other rows than the source;
    // this one, with "<", is a second guess and is not confirmed.
    // Replace the WHERE clause with the predicate of the real named query.
    private const string Sql = """
        SELECT p.[ProductId], p.[ProductName], p.[Sku], p.[UnitPrice], p.[IsDiscontinued]
        FROM [{{schema}}].[ShopProducts] AS p
        WHERE p.[IsDiscontinued] = 1 AND p.[UnitPrice] < @maxPrice
        """;

    public static List<ShopProduct> FindClearanceProducts(IDbConnection connection, decimal maxPrice)
        => connection.Query<ShopProduct>(Sql, new { maxPrice }).AsList();
}
```

REPORT:
```json
{
  "model": "Claude, made by Anthropic (exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system instruction about how to state time estimates; it had no bearing on the translation and was not used."
  ],
  "assumptions": [
    "STATUS: the three queries the check found to differ are not reliably corrected, because each depends on something that is not in the input. FindOrdersSince and FindCustomerByEmail run the same SQL as before and must be expected to differ again. FindClearanceProducts has a new, unconfirmed guess. Do not use these three until the missing parts named below are supplied.",
    "UNRESOLVED - FindOrdersSince: the mapping declares the filter 'tenant' (CompanyId = :companyId) on ShopOrder. No input file enables it, but the check found other rows than the source returns, and the most likely cause is that the application enables the filter where it opens the session. This is an inference; the check does not state the cause. The translation returns the orders of all companies, which would expose rows of other tenants. Missing: where the filter is enabled and where its companyId value comes from. The prescribed signature has no parameter for it, and no value was invented. The fix is the predicate 'AND o.[CompanyId] = @companyId' with that value.",
    "UNRESOLVED - FindCustomerByEmail and ShopCustomer.Email: the mapping reads and writes Email through Shop.Infrastructure.EncryptedStringType, whose source, algorithm and key are not in the input. The translation compares the parameter with the stored column value and returns the stored value, without encryption or decryption. Missing: the source of that type and its key. The fix is to encrypt the parameter before the query and to decrypt Email after it; an equality search works this way only if the encryption is deterministic.",
    "UNRESOLVED - FindClearanceProducts: the named query 'ShopProduct.Clearance' is called in ProductRepository.cs, but its definition is in none of the input files. The predicate 'IsDiscontinued = 1 AND UnitPrice <= @maxPrice' was found to return other rows than the source. It is replaced by 'IsDiscontinued = 1 AND UnitPrice < @maxPrice', which is again only a guess from the query name, the parameter name and the columns. The real query may use other columns, other conditions or an ORDER BY. Missing: the definition of the named query.",
    "FindCustomerByEmail sends the email parameter as varchar, to match the VARCHAR(200) column; the parameter type used by EncryptedStringType is unknown.",
    "FindOrdersSince sends 'since' explicitly as datetime2, on the assumption that the source runs with an NHibernate dialect and driver for SQL Server 2008 or later and the default setting for datetime parameters. This avoids the rounding of the datetime type.",
    "No source query whose text is given has an ORDER BY, so none was added; the row order is undefined, as in the source.",
    "The entity classes drop 'virtual', which only NHibernate proxies need, and keep the Equals and GetHashCode overrides of ShopOrder and ShopOrderLine. Non-nullable string properties are initialised with 'null!' to compile cleanly with nullable reference types enabled.",
    "Each query class is named after its method with the suffix 'Query', because a C# class cannot contain a method with its own name.",
    "I did not compile or run this version of the code."
  ]
}
```