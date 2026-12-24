FILE: Shop.cs | CSharpEntity
```csharp
using System;

namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = string.Empty;

    // The source maps this column with Shop.Infrastructure.EncryptedStringType, whose code is not
    // part of the input. Here the property holds the column value exactly as it is stored.
    public string Email { get; set; } = string.Empty;
}

public class ShopProduct
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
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
    private const string Sql =
        "SELECT o.[CompanyId], o.[OrderId], o.[CustomerId], o.[PlacedAt], o.[IsCancelled] " +
        "FROM [{{schema}}].[ShopOrders] AS o " +
        "WHERE o.[PlacedAt] >= @since";

    public static List<ShopOrder> FindOrdersSince(IDbConnection connection, DateTime since)
    {
        // Bound as datetime2, as NHibernate 5 does on SQL Server 2008 and later. Dapper's default
        // for DateTime is datetime, which would round the value to 1/300 of a second.
        var parameters = new DynamicParameters();
        parameters.Add("since", since, DbType.DateTime2);

        return connection.Query<ShopOrder>(Sql, parameters).ToList();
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
    private const string Sql =
        "SELECT l.[CompanyId], l.[OrderId], l.[LineNumber], l.[ProductId], l.[Quantity], l.[UnitPrice] " +
        "FROM [{{schema}}].[ShopOrderLines] AS l " +
        "WHERE l.[CompanyId] = @companyId AND l.[OrderId] = @orderId";

    public static List<ShopOrderLine> FindOrderLines(IDbConnection connection, int companyId, int orderId)
    {
        return connection.Query<ShopOrderLine>(Sql, new { companyId, orderId }).ToList();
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
    private const string Sql =
        "SELECT c.[CustomerId], c.[Name], c.[Email] " +
        "FROM [{{schema}}].[ShopCustomers] AS c " +
        "WHERE c.[Email] = @email";

    public static List<ShopCustomer> FindCustomerByEmail(IDbConnection connection, string email)
    {
        // The source binds and reads Email through Shop.Infrastructure.EncryptedStringType, whose
        // code is not part of the input. This translation compares and returns the stored value
        // unchanged; see the report.
        var parameters = new
        {
            email = new DbString { Value = email, IsAnsi = true }
        };

        return connection.Query<ShopCustomer>(Sql, parameters).ToList();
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
    private const string Sql =
        "SELECT c.[CustomerId] AS [CustomerId], c.[Name] AS [Name] " +
        "FROM [{{schema}}].[ShopCustomers] AS c";

    public static List<dynamic> FindCustomerNames(IDbConnection connection)
    {
        return connection.Query(Sql).ToList();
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
    private const string Sql =
        "SELECT p.[ProductId], p.[ProductName], p.[Sku], p.[UnitPrice], p.[IsDiscontinued] " +
        "FROM [{{schema}}].[ShopProducts] AS p " +
        "WHERE p.[UnitPrice] > @minPrice";

    public static List<ShopProduct> FindProductsAbovePrice(IDbConnection connection, decimal minPrice)
    {
        return connection.Query<ShopProduct>(Sql, new { minPrice }).ToList();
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
    // WARNING: the named query "ShopProduct.Clearance" is not defined in any file of the input.
    // The predicate below is a guess from the query name and its parameter, not a translation.
    // Replace it with the real definition before relying on this method.
    private const string Sql =
        "SELECT p.[ProductId], p.[ProductName], p.[Sku], p.[UnitPrice], p.[IsDiscontinued] " +
        "FROM [{{schema}}].[ShopProducts] AS p " +
        "WHERE p.[IsDiscontinued] = 1 AND p.[UnitPrice] <= @maxPrice";

    public static List<ShopProduct> FindClearanceProducts(IDbConnection connection, decimal maxPrice)
    {
        return connection.Query<ShopProduct>(Sql, new { maxPrice }).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Fable 5.2 (claude-fable-5-2)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system-reminder block attached automatically by the interface, containing the e-mail address of the user's account. It was ignored and is not used anywhere in the translation.",
    "An environment block supplied by the interface (working directory, platform and OS version, shell, current date, model identity). Only the model identity was used, for the 'model' field of this report; the rest was ignored."
  ],
  "assumptions": [
    "UNVERIFIABLE - named query: 'ShopProduct.Clearance' is fetched with GetNamedQuery, but no input file defines it (Shop.hbm.xml has no <query> or <sql-query> element). The SQL in FindClearanceProducts.cs (IsDiscontinued = 1 AND UnitPrice <= @maxPrice) is a guess from the query name and the parameter name, not a translation. Its rows may differ from the source and it must be replaced with the real definition.",
    "UNVERIFIABLE - custom type: ShopCustomer.Email is mapped with Shop.Infrastructure.EncryptedStringType, whose source is not in the input. The translation treats the column as a plain VARCHAR(200): FindCustomerByEmail compares the stored value with the unchanged 'email' argument and returns the stored value unchanged. If the type encrypts on write and decrypts on read, both the filter and the returned Email values differ from the source, and the transformation must be ported by hand.",
    "The 'email' parameter is sent as non-Unicode varchar (DbString with IsAnsi = true, default length) because the column is VARCHAR. Which SQL type EncryptedStringType declares for its parameter is unknown. If the source sends nvarchar, the comparison follows Unicode rules instead and can differ for non-ASCII values.",
    "The NHibernate filter 'tenant' on ShopOrder is assumed not to be enabled. The repositories never call EnableFilter, the session comes from outside, and FindOrdersSince has no companyId parameter. FindOrdersSince therefore has no CompanyId restriction. If the session enables the filter, add 'AND o.[CompanyId] = @companyId'.",
    "The 'since' parameter is bound as datetime2 (DbType.DateTime2 through DynamicParameters), assuming the source runs with an MsSql2008-or-later dialect without sql_types.keep_datetime, where NHibernate 5 binds the DateTime type as datetime2 at full precision. Dapper's default for DateTime is datetime, which would round the value to 1/300 s and could change the result of >= against the DATETIME2(3) column.",
    "Decimal parameters (minPrice, maxPrice) are sent with their exact value. NHibernate's SqlClient driver sets a fixed default precision and scale on decimal parameters, so an argument with more decimal places than that scale could be rounded or truncated in the source. The arguments are assumed not to exceed that scale.",
    "No ORDER BY was added, because the source queries have none. The order of rows is undefined in the source and in the translation.",
    "FindCustomerNames returns dynamic rows with the columns CustomerId (int) and Name (string), in place of the object[] rows of the source.",
    "Shop.hbm.xml has no counterpart file, because Dapper has no mapping file. The mapping is carried by the explicit column lists of the queries, whose column names equal the property names. The filter definition and the 'assigned' id generators have no equivalent in read-only queries.",
    "Entity classes: 'virtual' was removed, string properties are initialised to string.Empty to avoid nullable warnings, and the Equals/GetHashCode overrides of ShopOrder and ShopOrderLine were kept.",
    "Each query class is named <MethodName>Query (for example FindOrdersSinceQuery), because a C# class cannot contain a member with the class's own name. The method names and parameter names are those of the source.",
    "No commandTimeout is passed; the 120-second timeout is taken to come from the caller's connection.",
    "Nothing was compiled or run; the code is untested."
  ]
}
```