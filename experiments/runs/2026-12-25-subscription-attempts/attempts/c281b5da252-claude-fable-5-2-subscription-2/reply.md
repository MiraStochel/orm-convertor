FILE: Shop.cs | CSharpEntity
```csharp
using System;

namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = string.Empty;

    // Holds the value of the column exactly as it is stored. The source maps this column with the
    // custom type Shop.Infrastructure.EncryptedStringType, whose code is not part of the input;
    // its conversion is NOT reproduced here (see the report).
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
    public static List<ShopOrder> FindOrdersSince(IDbConnection connection, DateTime since)
    {
        const string sql =
            "SELECT o.[CompanyId], o.[OrderId], o.[CustomerId], o.[PlacedAt], o.[IsCancelled] " +
            "FROM [{{schema}}].[ShopOrders] AS o " +
            "WHERE o.[PlacedAt] >= @since";

        // NHibernate's DateTime type sends a datetime2 parameter. A plain DateTime argument would
        // go to SQL Server as datetime and be rounded to 1/300 s, which changes the comparison
        // with the DATETIME2(3) column.
        var parameters = new DynamicParameters();
        parameters.Add("since", since, DbType.DateTime2);

        return connection.Query<ShopOrder>(sql, parameters).AsList();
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
    public static List<ShopOrderLine> FindOrderLines(IDbConnection connection, int companyId, int orderId)
    {
        const string sql =
            "SELECT l.[CompanyId], l.[OrderId], l.[LineNumber], l.[ProductId], l.[Quantity], l.[UnitPrice] " +
            "FROM [{{schema}}].[ShopOrderLines] AS l " +
            "WHERE l.[CompanyId] = @companyId AND l.[OrderId] = @orderId";

        return connection.Query<ShopOrderLine>(sql, new { companyId, orderId }).AsList();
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
    public static List<ShopCustomer> FindCustomerByEmail(IDbConnection connection, string email)
    {
        // WARNING: the source maps Email with the custom type
        // Shop.Infrastructure.EncryptedStringType, whose code is not part of the input.
        // NHibernate passes the parameter and the values it reads through that type; this
        // translation compares and returns the stored column value unchanged (see the report).
        const string sql =
            "SELECT c.[CustomerId], c.[Name], c.[Email] " +
            "FROM [{{schema}}].[ShopCustomers] AS c " +
            "WHERE c.[Email] = @email";

        // The column is VARCHAR(200): the parameter is sent as varchar.
        var parameters = new { email = new DbString { Value = email, IsAnsi = true } };

        return connection.Query<ShopCustomer>(sql, parameters).AsList();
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
    public static List<dynamic> FindCustomerNames(IDbConnection connection)
    {
        const string sql =
            "SELECT c.[CustomerId], c.[Name] " +
            "FROM [{{schema}}].[ShopCustomers] AS c";

        return connection.Query<dynamic>(sql).AsList();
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
    public static List<ShopProduct> FindProductsAbovePrice(IDbConnection connection, decimal minPrice)
    {
        const string sql =
            "SELECT p.[ProductId], p.[ProductName], p.[Sku], p.[UnitPrice], p.[IsDiscontinued] " +
            "FROM [{{schema}}].[ShopProducts] AS p " +
            "WHERE p.[UnitPrice] > @minPrice";

        // NHibernate's SQL Server driver declares a decimal parameter without mapped
        // precision as decimal(p, 10); the same scale is declared here so that a value with
        // more than 10 decimal places is adjusted in the same way.
        var parameters = new DynamicParameters();
        parameters.Add("minPrice", minPrice, DbType.Decimal, precision: 29, scale: 10);

        return connection.Query<ShopProduct>(sql, parameters).AsList();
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
        // NOT TRANSLATED: the source method runs the named query "ShopProduct.Clearance", and
        // the input (Shop.hbm.xml) contains no definition of that query. Its text is unknown,
        // so no SQL is invented here; over the given mapping NHibernate itself fails with
        // "Named query not known: ShopProduct.Clearance".
        throw new NotSupportedException(
            "The named query 'ShopProduct.Clearance' is not defined in the supplied NHibernate mapping; " +
            "FindClearanceProducts cannot be translated until its text is known.");
    }
}
```

REPORT:
```json
{
  "model": "Claude, model Fable 5.2 (claude-fable-5-2)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface attached a note with the email address of the user's account; it was ignored and is not used anywhere in the answer.",
    "The interface supplied an environment description (working directory, platform, shell, OS version, current date); it was ignored."
  ],
  "assumptions": [
    "NOT TRANSLATED - FindClearanceProducts: the source runs the named query 'ShopProduct.Clearance', but the input contains no <query> or <sql-query> element with that name, so its text is unknown. I did not invent a condition. The method keeps the required signature and throws NotSupportedException; over the given mapping NHibernate itself would fail with 'Named query not known'. Once the query text is supplied, the method body has to be written.",
    "NOT REPRODUCED - ShopCustomer.Email: the source maps the column with the custom type Shop.Infrastructure.EncryptedStringType, whose code is not in the input. NHibernate passes the :email parameter and every value read from the column through that type. The translation compares the argument with the stored value unchanged and returns the stored value unchanged. If the type really transforms values (encryption or decryption), FindCustomerByEmail returns other rows and other Email values than the source, until the same conversion is applied to the argument and to the Email values that are read.",
    "FindCustomerByEmail sends @email as varchar (DbString with IsAnsi = true), because the column is VARCHAR(200). The SQL type that the custom type declares is unknown; if it declares a Unicode string, the source compares with nvarchar rules, which can differ from varchar rules under SQL_Latin1_General_CP1_CI_AS for some special characters.",
    "The filter 'tenant' on ShopOrder is not applied. NHibernate filters are disabled unless the session enables them, and the supplied repository code never enables it; FindOrdersSince also has no companyId parameter. FindOrdersSince therefore returns the orders of all companies. If the caller's session enables the filter, the condition CompanyId = @companyId and a parameter for it must be added.",
    "FindOrdersSince sends @since as datetime2 (DbType.DateTime2), as the NHibernate DateTime type does on SQL Server 2008 and later. With the Dapper default the value would be sent as datetime and rounded to 1/300 second, which could change the result of the comparison with the DATETIME2(3) column.",
    "FindProductsAbovePrice declares @minPrice as decimal(29,10). This mirrors, from memory, the default precision and scale that the NHibernate 5 SQL Server driver sets on a decimal parameter (scale 10; the precision is 28 or 29, I chose 29). It matters only for an argument with more than 10 decimal places or more than 18 digits before the decimal point.",
    "No query has an ORDER BY, as in the source; the order of the rows is not defined in either version.",
    "FindCustomerNames returns dynamic rows with the columns CustomerId and Name, in place of the object[] rows of the source.",
    "Entities: 'virtual' was removed, because Dapper needs no proxies. The non-nullable string properties are initialised with string.Empty to compile without nullable warnings; all mapped columns are NOT NULL. The Equals and GetHashCode overrides of ShopOrder and ShopOrderLine are kept as in the input.",
    "Shop.hbm.xml has no counterpart file in Dapper: its table, schema and column mapping is written into the SQL texts, and the columns map to the properties by name. The repository classes are replaced by one static class per query, named <MethodName>Query, because a C# class cannot contain a method with the name of the class.",
    "Each file also writes the using directives System, System.Collections.Generic and System.Linq explicitly, although the caller supplies them as implicit usings; this is harmless."
  ]
}
```