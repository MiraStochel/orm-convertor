FILE: Shop.cs | CSharpEntity
```csharp
using System;

namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = string.Empty;

    // Holds the value of the Email column exactly as it is stored.
    // The source maps this property with the custom type Shop.Infrastructure.EncryptedStringType,
    // whose code is not part of the input; its transformation is not reproduced (see the report).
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
using Dapper;

namespace Shop;

public static class FindOrdersSinceQuery
{
    private const string Sql =
        "SELECT o.[CompanyId], o.[OrderId], o.[CustomerId], o.[PlacedAt], o.[IsCancelled] " +
        "FROM [{{schema}}].[ShopOrders] o " +
        "WHERE o.[PlacedAt] >= @since";

    public static List<ShopOrder> FindOrdersSince(IDbConnection connection, DateTime since)
    {
        // NHibernate 5 binds its DateTime type as datetime2 on SQL Server 2008 and later.
        // Dapper would bind a DateTime as the legacy datetime type (rounded to 1/300 s),
        // which changes the comparison with the DATETIME2(3) column, so the type is set explicitly.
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
    private const string Sql =
        "SELECT l.[CompanyId], l.[OrderId], l.[LineNumber], l.[ProductId], l.[Quantity], l.[UnitPrice] " +
        "FROM [{{schema}}].[ShopOrderLines] l " +
        "WHERE l.[CompanyId] = @companyId AND l.[OrderId] = @orderId";

    public static List<ShopOrderLine> FindOrderLines(IDbConnection connection, int companyId, int orderId)
    {
        return connection.Query<ShopOrderLine>(Sql, new { companyId, orderId }).AsList();
    }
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
    private const string Sql =
        "SELECT c.[CustomerId], c.[Name], c.[Email] " +
        "FROM [{{schema}}].[ShopCustomers] c " +
        "WHERE c.[Email] = @email";

    public static List<ShopCustomer> FindCustomerByEmail(IDbConnection connection, string email)
    {
        // The source maps Email with the custom type Shop.Infrastructure.EncryptedStringType,
        // whose code is not part of the input. Its transformation of the parameter and of the
        // returned value is not reproduced: the parameter is compared with the stored column
        // value as given, and the stored value is returned unchanged (see the report).
        return connection.Query<ShopCustomer>(Sql, new { email }).AsList();
    }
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
    private const string Sql =
        "SELECT c.[CustomerId], c.[Name] " +
        "FROM [{{schema}}].[ShopCustomers] c";

    public static List<dynamic> FindCustomerNames(IDbConnection connection)
    {
        return connection.Query(Sql).AsList();
    }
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
    private const string Sql =
        "SELECT p.[ProductId], p.[ProductName], p.[Sku], p.[UnitPrice], p.[IsDiscontinued] " +
        "FROM [{{schema}}].[ShopProducts] p " +
        "WHERE p.[UnitPrice] > @minPrice";

    public static List<ShopProduct> FindProductsAbovePrice(IDbConnection connection, decimal minPrice)
    {
        // The SQL Server drivers of NHibernate 5.3 and later bind a decimal parameter with the
        // default cast precision and scale, decimal(29,10) (recalled from memory, see the report);
        // the same declaration is used here so that a value with more than ten decimal places
        // is adjusted by the client in the same way.
        var parameters = new DynamicParameters();
        parameters.Add("minPrice", minPrice, DbType.Decimal, precision: 29, scale: 10);

        return connection.Query<ShopProduct>(Sql, parameters).AsList();
    }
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
    public static List<ShopProduct> FindClearanceProducts(IDbConnection connection, decimal maxPrice)
    {
        // The source runs the named query "ShopProduct.Clearance", but the input defines no such
        // query: Shop.hbm.xml has no <query> or <sql-query> element and the classes carry none.
        // Its text is unknown, so no SQL is invented here. With the mapping as given, NHibernate
        // itself fails with a MappingException ("Named query not known: ShopProduct.Clearance").
        throw new NotSupportedException(
            "The named query 'ShopProduct.Clearance' is not defined in the translated input; " +
            "its SQL cannot be derived. Supply the definition of the named query to translate it.");
    }
}
```

REPORT:
```json
{
  "model": "Fable 5.2 (model ID claude-fable-5-2)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "An automatically attached account note containing the user's email address - ignored, not used and not reproduced here.",
    "The environment block of the interface (working directory, platform, shell, OS version, current date, model name) - ignored, except that the model name is reported in the field 'model'."
  ],
  "assumptions": [
    "NOT TRANSLATED - FindClearanceProducts: the source calls the named query 'ShopProduct.Clearance', but the input defines no such query (Shop.hbm.xml has no <query> or <sql-query> element). Its text is unknown, so I did not invent SQL. The method keeps the required signature and throws NotSupportedException, which mirrors NHibernate failing with a MappingException ('Named query not known') on the mapping as given. To translate it, the definition of the named query is needed.",
    "NOT VERIFIABLY EQUIVALENT - FindCustomerByEmail: ShopCustomer.Email is mapped with the custom type Shop.Infrastructure.EncryptedStringType, whose code is not in the input. In NHibernate that type transforms both the bound parameter and the value read into the entity. The translation does not reproduce this: it compares the parameter as given with the stored column value and returns the stored value unchanged. If the type really encrypts, the rows and the Email values will differ from the source until the same transformation is applied to the parameter and to the result. The parameter is sent as a default Dapper string (nvarchar(4000)); the SQL type the custom type declares is unknown.",
    "The filter 'tenant' on ShopOrder is not applied in FindOrdersSince: an NHibernate filter is active only when the session enables it, the repository never enables it, and the method has no companyId parameter. If the caller's session enables the filter, the source would add 'CompanyId = :companyId' and this translation would not.",
    "FindOrdersSince binds 'since' as DbType.DateTime2 through DynamicParameters, because NHibernate 5 binds its DateTime type as datetime2 on SQL Server 2008+ (assuming the default setting sql_types.keep_datetime = false), whereas Dapper's default for DateTime is the legacy datetime type, which rounds to 1/300 s and changes the comparison with the DATETIME2(3) column.",
    "FindProductsAbovePrice binds 'minPrice' as decimal(29,10). I recall from memory, without having verified it, that the SQL Server drivers of NHibernate 5.3+ bind decimal parameters with the dialect's default cast precision and scale (29 and 10, assuming query.default_cast_precision and query.default_cast_scale are not configured). This only matters for values with more than ten decimal places or more than nineteen integer digits; for all other values it behaves like Dapper's default binding. If NHibernate 5.7.0 in fact still uses decimal(28,5), values with six to ten decimal places would be adjusted by the source but not by this translation.",
    "The HQL queries have no ORDER BY, so the SQL has none either; the row order is whatever SQL Server returns, as in the source. I assumed the comparison of rows does not depend on an order the source does not define.",
    "Shop.hbm.xml has no file counterpart in Dapper: its table, schema and column mappings are carried by the entity classes in Shop.cs and by the SQL text of each query. The composite ids and the 'assigned' generators affect only writes and identity and need no translation for these read queries.",
    "Each query lives in a static class named <MethodName>Query (for example FindOrdersSinceQuery.FindOrdersSince), because a C# class cannot contain a member with its own name; the method names and parameter names are those of the source.",
    "The entity classes keep the Equals/GetHashCode overrides of ShopOrder and ShopOrderLine from the source, drop 'virtual', which Dapper does not need, and initialise string properties to string.Empty to compile cleanly with nullable reference types enabled.",
    "FindCustomerNames returns Dapper's dynamic rows with the columns CustomerId (int) and Name (string), in place of the object[] rows of the source.",
    "All of the NHibernate, Dapper and SqlClient behaviour described here comes from memory; nothing was compiled or run."
  ]
}
```