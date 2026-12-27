FILE: ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = null!;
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
        SELECT o.[CompanyId], o.[OrderId], o.[CustomerId], o.[PlacedAt], o.[IsCancelled]
        FROM [{{schema}}].[ShopOrders] AS o
        WHERE o.[PlacedAt] >= @since
        """;

    public static List<ShopOrder> FindOrdersSince(IDbConnection connection, DateTime since)
    {
        // Bound as datetime2: a datetime parameter would be rounded to 1/300 s
        // and could miss rows at the boundary of the datetime2(3) column.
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

    // The source maps Email through Shop.Infrastructure.EncryptedStringType, whose code
    // is not part of the input. Email is compared and returned here as it is stored,
    // without any encryption or decryption.
    public static List<ShopCustomer> FindCustomerByEmail(IDbConnection connection, string email)
    {
        var parameters = new DynamicParameters();
        parameters.Add("email", email, DbType.AnsiString);

        return connection.Query<ShopCustomer>(Sql, parameters).ToList();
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
    {
        // decimal(28,5) is the type NHibernate's SQL Server driver is assumed to give
        // a decimal parameter without a declared precision.
        var parameters = new DynamicParameters();
        parameters.Add("minPrice", minPrice, DbType.Decimal, precision: 28, scale: 5);

        return connection.Query<ShopProduct>(Sql, parameters).ToList();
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
    // The text of the named query "ShopProduct.Clearance" is not part of the input.
    // This condition is a guess from the names of the query, its parameter and the
    // columns; check it against the real definition before use.
    private const string Sql = """
        SELECT p.[ProductId], p.[ProductName], p.[Sku], p.[UnitPrice], p.[IsDiscontinued]
        FROM [{{schema}}].[ShopProducts] AS p
        WHERE p.[IsDiscontinued] = 1 AND p.[UnitPrice] <= @maxPrice
        """;

    public static List<ShopProduct> FindClearanceProducts(IDbConnection connection, decimal maxPrice)
    {
        var parameters = new DynamicParameters();
        parameters.Add("maxPrice", maxPrice, DbType.Decimal, precision: 28, scale: 5);

        return connection.Query<ShopProduct>(Sql, parameters).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A context block supplied by the interface with the user's e-mail address (not used in the translation)",
    "The system prompt of the interface: it names the agent SDK and the model, gives a note on writing speed and time estimates, and describes the environment (working directory, operating system, shell, date, handling of downloaded files); used only for the model name in this report"
  ],
  "assumptions": [
    "FindClearanceProducts: UNRESOLVED, the input lacks the definition. The source calls the named query 'ShopProduct.Clearance', but neither Shop.hbm.xml nor any other input file contains its text. I guessed the condition 'IsDiscontinued = 1 AND UnitPrice <= @maxPrice' from the names. If the real query has no condition on IsDiscontinued, uses '<' instead of '<=', or has other conditions or an ordering, the translation returns additional, missing or differently ordered rows. The SQL must be checked against the real definition.",
    "FindCustomerByEmail: UNRESOLVED, the input lacks the type. Email is mapped with Shop.Infrastructure.EncryptedStringType, whose code (algorithm, key, encoding, parameter type) is not in the input. The translation assumes that the stored value equals the property value: it compares the parameter with the column as stored and returns the column as stored. If the type really encrypts, the source finds the customer by the encrypted parameter and returns the decrypted Email, while the translation usually finds no row for a plain-text address, and any row it does return carries the stored ciphertext in Email. A correct translation needs the type's conversion applied to the parameter before the query and to Email after it.",
    "FindCustomerByEmail: the parameter is bound as varchar (DbType.AnsiString) to match the VARCHAR(200) column; the SQL type that EncryptedStringType declares is unknown. If it declares a Unicode string, the comparison follows nvarchar rules, and values with characters outside code page 1252 could match differently.",
    "FindOrdersSince: the mapping of ShopOrder declares the filter 'tenant' (CompanyId = :companyId), which NHibernate applies only when it is enabled on the session. No input code enables it and the method has no companyId parameter, so the translation returns the orders of all companies. If the code that creates the session enables the filter, the source returns only the orders of that one company, and the translation returns the orders of other companies in addition.",
    "FindOrdersSince: the NHibernate configuration is not in the input. I assumed a dialect for SQL Server 2008 or later without the setting sql_types.keep_datetime, so that NHibernate binds 'since' as datetime2 without rounding; the translation binds datetime2 as well. If the source binds datetime instead, 'since' is rounded to 1/300 second, and rows whose PlacedAt lies within a few milliseconds of 'since' may be in one result and not in the other.",
    "FindProductsAbovePrice, FindClearanceProducts: I assumed from memory that the SQL Server driver of NHibernate 5.7.0 binds a decimal parameter without a declared precision as decimal(28,5), and the translation binds it the same way. If that does not hold, the results can differ only for a price argument with more than five decimal places, which the translation rounds to five: products whose UnitPrice lies at that boundary could be added or missing."
  ]
}
```