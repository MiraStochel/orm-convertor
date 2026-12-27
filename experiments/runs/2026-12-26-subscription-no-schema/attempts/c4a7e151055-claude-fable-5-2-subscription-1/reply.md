FILE: Shop.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = string.Empty;

    // The source maps this column through Shop.Infrastructure.EncryptedStringType, whose code is not
    // part of the input. This property carries the value exactly as the column stores it.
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
using System.Data;
using Dapper;

namespace Shop;

public static class FindOrdersSinceQuery
{
    private const string Sql =
        "SELECT o.[CompanyId] AS [CompanyId], o.[OrderId] AS [OrderId], o.[CustomerId] AS [CustomerId], " +
        "o.[PlacedAt] AS [PlacedAt], o.[IsCancelled] AS [IsCancelled] " +
        "FROM {{schema}}.[ShopOrders] AS o " +
        "WHERE o.[PlacedAt] >= @since";

    public static List<ShopOrder> FindOrdersSince(IDbConnection connection, DateTime since)
    {
        // NHibernate 5 sends a DateTime parameter to SQL Server 2008+ as datetime2(7).
        // Dapper's default is datetime, which rounds to 1/300 s and could move the boundary of ">=".
        var parameters = new DynamicParameters();
        parameters.Add("since", since, DbType.DateTime2);

        return connection.Query<ShopOrder>(Sql, parameters).AsList();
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
    private const string Sql =
        "SELECT l.[CompanyId] AS [CompanyId], l.[OrderId] AS [OrderId], l.[LineNumber] AS [LineNumber], " +
        "l.[ProductId] AS [ProductId], l.[Quantity] AS [Quantity], l.[UnitPrice] AS [UnitPrice] " +
        "FROM {{schema}}.[ShopOrderLines] AS l " +
        "WHERE l.[CompanyId] = @companyId AND l.[OrderId] = @orderId";

    public static List<ShopOrderLine> FindOrderLines(IDbConnection connection, int companyId, int orderId)
    {
        return connection.Query<ShopOrderLine>(Sql, new { companyId, orderId }).AsList();
    }
}
```

FILE: FindCustomerByEmail.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindCustomerByEmailQuery
{
    private const string Sql =
        "SELECT c.[CustomerId] AS [CustomerId], c.[Name] AS [Name], c.[Email] AS [Email] " +
        "FROM {{schema}}.[ShopCustomers] AS c " +
        "WHERE c.[Email] = @email";

    // NOT EQUIVALENT TO THE SOURCE AS IT STANDS: NHibernate passes both the parameter and the column
    // value through Shop.Infrastructure.EncryptedStringType, whose code is not part of the input.
    // This method compares the stored value with the parameter as given and returns the stored value.
    public static List<ShopCustomer> FindCustomerByEmail(IDbConnection connection, string email)
    {
        return connection.Query<ShopCustomer>(Sql, new { email }).AsList();
    }
}
```

FILE: FindCustomerNames.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindCustomerNamesQuery
{
    private const string Sql =
        "SELECT c.[CustomerId] AS [CustomerId], c.[Name] AS [Name] " +
        "FROM {{schema}}.[ShopCustomers] AS c";

    public static List<dynamic> FindCustomerNames(IDbConnection connection)
    {
        return connection.Query(Sql).AsList();
    }
}
```

FILE: FindProductsAbovePrice.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindProductsAbovePriceQuery
{
    private const string Sql =
        "SELECT p.[ProductId] AS [ProductId], p.[ProductName] AS [ProductName], p.[Sku] AS [Sku], " +
        "p.[UnitPrice] AS [UnitPrice], p.[IsDiscontinued] AS [IsDiscontinued] " +
        "FROM {{schema}}.[ShopProducts] AS p " +
        "WHERE p.[UnitPrice] > @minPrice";

    public static List<ShopProduct> FindProductsAbovePrice(IDbConnection connection, decimal minPrice)
    {
        // NHibernate's SQL Server drivers send a Decimal parameter without a mapped precision
        // as decimal(28,5); Dapper's default would send the value with its own scale.
        var parameters = new DynamicParameters();
        parameters.Add("minPrice", minPrice, DbType.Decimal, precision: 28, scale: 5);

        return connection.Query<ShopProduct>(Sql, parameters).AsList();
    }
}
```

FILE: FindClearanceProducts.cs | CSharpQuery
```csharp
using System.Data;

namespace Shop;

public static class FindClearanceProductsQuery
{
    // NOT TRANSLATED: the source calls session.GetNamedQuery("ShopProduct.Clearance"), but the input
    // defines no named query of that name (Shop.hbm.xml has no <query> or <sql-query> element).
    // Its text is unknown, so no SQL is invented here; the method fails loudly instead of returning
    // rows that only look right.
    public static List<ShopProduct> FindClearanceProducts(IDbConnection connection, decimal maxPrice)
        => throw new NotSupportedException(
            "The named query 'ShopProduct.Clearance' is not defined in the translated input; " +
            "its SQL cannot be derived. Supply the <query>/<sql-query> definition to complete this method.");
}
```

REPORT:
```json
{
  "model": "Fable 5.2 (model ID claude-fable-5-2), running as a Claude agent built on Anthropic's Claude Agent SDK",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface attached the user's e-mail address as account context; it was ignored and is not repeated here.",
    "The interface supplied environment information (working directory, platform, shell, OS version, current date); it was ignored."
  ],
  "assumptions": [
    "NOT TRANSLATED - FindClearanceProducts: the source runs the named query 'ShopProduct.Clearance', but no input file defines it (Shop.hbm.xml has no <query> or <sql-query> element). Its text is unknown and I did not invent one. The method exists with the required signature so the assembly compiles, and throws NotSupportedException. With only the given mapping, NHibernate itself would throw a MappingException for an unknown named query. The definition is needed to finish this file.",
    "NOT EQUIVALENT AS IT STANDS - ShopCustomer.Email and FindCustomerByEmail: the column is mapped through the custom type Shop.Infrastructure.EncryptedStringType, whose code is not in the input. NHibernate uses it to transform both the :email parameter before the comparison and the column value on read. I did not guess the algorithm. The translation compares the stored value with the parameter as given and returns Email as stored. If the type really encrypts, this query returns different rows and different Email values than the source until the same transformation is applied to the parameter and the result.",
    "The Email column is assumed to be a character column (varchar/nvarchar) readable as string. The parameter is sent as Dapper's default nvarchar(4000); the SQL type the custom type declares is unknown.",
    "FindCustomerNames does not touch Email and is unaffected by the custom type.",
    "The filter 'tenant' on ShopOrder is assumed not enabled: NHibernate filters are off until session.EnableFilter(\"tenant\") is called, no given code calls it, and FindOrdersSince takes only 'since'. So no CompanyId condition is added. If the caller's session enables the filter, the query needs 'AND o.CompanyId = @companyId'.",
    "FindOrdersSince: the source is assumed to use an MsSql2008-or-later dialect with the default sql_types.keep_datetime = false, so NHibernate sends 'since' as datetime2(7). The translation sets DbType.DateTime2 explicitly, because Dapper's default (datetime) rounds to 1/300 s.",
    "FindProductsAbovePrice: NHibernate's SqlClientDriver and MicrosoftDataSqlClientDriver send a Decimal parameter without a mapped precision as decimal(28,5) (from memory of the driver constants), so the translation sets precision 28 and scale 5. A value with more than 5 decimal places is rounded by Microsoft.Data.SqlClient. If the source runs on System.Data.SqlClient, which truncates, the sixth decimal place can still differ.",
    "No query has an ORDER BY, in the source or in the translation; row order is whatever SQL Server returns for the equivalent statement.",
    "The mapped ids (CustomerId; ProductId; CompanyId+OrderId; CompanyId+OrderId+LineNumber) are assumed unique and not null in the tables, and not-null columns are assumed to hold no NULLs. Otherwise NHibernate would collapse duplicate ids to one instance or throw, while Dapper returns each row as it is.",
    "The schema is written unquoted as {{schema}}.[Table], as NHibernate emits it from schema=\"{{schema}}\"; table and column names are bracketed.",
    "Shop.hbm.xml has no file of its own in Dapper: its table and column mapping is in Shop.cs and in the SQL texts. All four entity classes stay in Shop.cs.",
    "Entity properties are no longer virtual (Dapper needs no proxies); string properties are initialised to string.Empty to compile cleanly under nullable reference types; the Equals/GetHashCode overrides are kept.",
    "Each query class is named <MethodName>Query, because a C# member cannot have the name of its enclosing type; method and parameter names are unchanged.",
    "The command timeout is left at the connection's default; the translation sets none.",
    "Nothing was compiled or run; the code is written from memory of the NHibernate 5.7 and Dapper 2.1 APIs."
  ]
}
```