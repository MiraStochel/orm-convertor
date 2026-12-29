FILE: ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = null!;

    // The source maps this column through Shop.Infrastructure.EncryptedStringType.
    // Dapper reads the column as it is stored, that is, without decryption.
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
    // The "tenant" filter of the source mapping is not applied: the source method does not enable it.
    private const string Sql = """
        SELECT o.CompanyId, o.OrderId, o.CustomerId, o.PlacedAt, o.IsCancelled
        FROM {{schema}}.ShopOrders AS o
        WHERE o.PlacedAt >= @since
        """;

    public static List<ShopOrder> FindOrdersSince(IDbConnection connection, DateTime since)
    {
        // NHibernate 5 sends DateTime parameters as datetime2; the default here would be datetime,
        // which rounds the value to 1/300 of a second.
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
        SELECT l.CompanyId, l.OrderId, l.LineNumber, l.ProductId, l.Quantity, l.UnitPrice
        FROM {{schema}}.ShopOrderLines AS l
        WHERE l.CompanyId = @companyId AND l.OrderId = @orderId
        """;

    public static List<ShopOrderLine> FindOrderLines(IDbConnection connection, int companyId, int orderId)
        => connection.Query<ShopOrderLine>(Sql, new { companyId, orderId }).ToList();
}
```

FILE: FindCustomerByEmail.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;

namespace Shop;

public static class FindCustomerByEmailQuery
{
    // NOT TRANSLATED: the source encrypts the parameter and decrypts the column through
    // Shop.Infrastructure.EncryptedStringType, whose code is not part of the input.
    // Comparing the plain text with the stored value would silently return wrong results,
    // so the method fails until the algorithm and its key are supplied.
    public static List<ShopCustomer> FindCustomerByEmail(IDbConnection connection, string email)
        => throw new NotSupportedException(
            "FindCustomerByEmail cannot be translated: the implementation of "
            + "Shop.Infrastructure.EncryptedStringType, which encrypts ShopCustomers.Email, is missing from the input.");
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
        SELECT c.CustomerId, c.Name
        FROM {{schema}}.ShopCustomers AS c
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
        SELECT p.ProductId, p.ProductName, p.Sku, p.UnitPrice, p.IsDiscontinued
        FROM {{schema}}.ShopProducts AS p
        WHERE p.UnitPrice > @minPrice
        """;

    public static List<ShopProduct> FindProductsAbovePrice(IDbConnection connection, decimal minPrice)
        => connection.Query<ShopProduct>(Sql, new { minPrice }).ToList();
}
```

FILE: FindClearanceProducts.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;

namespace Shop;

public static class FindClearanceProductsQuery
{
    // NOT TRANSLATED: the source runs the named query "ShopProduct.Clearance", whose text is
    // not part of the input (Shop.hbm.xml holds no <query> or <sql-query> element).
    // The method fails instead of returning the rows of an invented condition.
    public static List<ShopProduct> FindClearanceProducts(IDbConnection connection, decimal maxPrice)
        => throw new NotSupportedException(
            "FindClearanceProducts cannot be translated: the definition of the named query "
            + "'ShopProduct.Clearance' is missing from the input.");
}
```

REPORT:
```json
{
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied the user's e-mail address; it was ignored and its value is not repeated here.",
    "The interface supplied a system prompt with agent identity, general working instructions, and environment details (working directory, operating system, shell, model name, current date); only the model name was used, for this report."
  ],
  "assumptions": [
    "NOT TRANSLATED - FindCustomerByEmail: ShopCustomer.Email is mapped through Shop.Infrastructure.EncryptedStringType, whose source, algorithm and key are not in the input. The method compiles but throws NotSupportedException, because comparing the plain e-mail with the stored value would silently give wrong results. To complete it, the encryption and decryption code is needed. If the encryption is deterministic, the parameter can be encrypted before an equality comparison and Email decrypted after reading.",
    "NOT TRANSLATED - FindClearanceProducts: the named query 'ShopProduct.Clearance' is not defined in Shop.hbm.xml or anywhere else in the input. The method compiles but throws NotSupportedException. Judging only by the names, the condition might be IsDiscontinued = 1 AND UnitPrice <= @maxPrice, but this is a guess and was deliberately not put into the code. The definition of the named query is needed.",
    "FindOrdersSince: the mapping declares the filter 'tenant' (CompanyId = :companyId) on ShopOrder. NHibernate applies a filter only when the session enables it, and no input file does so. The translation therefore returns the orders of all companies. If the application enables the filter elsewhere, the query lacks the condition CompanyId = @companyId and would expose rows of other tenants; the prescribed signature has no parameter for it.",
    "FindOrdersSince: the parameter is sent as datetime2, as NHibernate 5 does with a SQL Server 2008 or later dialect, assuming that sql_types.keep_datetime is not set to true. The input does not show the NHibernate configuration.",
    "ShopCustomer.Email remains a string property and would hold the stored, undecrypted value if a query read it. No translated query that runs reads this column. It is assumed to be a character column.",
    "The source queries have no ORDER BY, so none was added; the order of the rows is unspecified in both versions.",
    "The virtual modifiers and the Equals/GetHashCode overrides of ShopOrder and ShopOrderLine were left out, because they served NHibernate proxies and composite identifiers and plain classes were requested. Code that compares these entities by key would need the overrides back.",
    "Non-nullable string properties are initialised with null! to compile cleanly with nullable reference types; all of them are mapped not-null in the source.",
    "Each query class is named after its method with the suffix Query, because a C# class cannot contain a method with the name of the class.",
    "The placeholder for the schema is assumed to be replaced with a name that is valid in T-SQL without additional quoting.",
    "The code was not compiled or run."
  ]
}
```