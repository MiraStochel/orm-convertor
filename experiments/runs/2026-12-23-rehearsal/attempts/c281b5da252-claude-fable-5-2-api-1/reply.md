FILE: Shop.cs | CSharpEntity
```csharp
using System;

namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = string.Empty;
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
        "FROM [{{schema}}].[ShopOrders] AS o " +
        "WHERE o.[PlacedAt] >= @since";

    public static List<ShopOrder> FindOrdersSince(IDbConnection connection, DateTime since)
    {
        // NHibernate's "DateTime" type sends the parameter as datetime2 on SQL Server 2008+.
        // Dapper's default for System.DateTime is the legacy datetime type (1/300 s rounding),
        // which changes the result of the comparison with the DATETIME2(3) column.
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
        "FROM [{{schema}}].[ShopOrderLines] AS l " +
        "WHERE l.[CompanyId] = @companyId AND l.[OrderId] = @orderId";

    public static List<ShopOrderLine> FindOrderLines(IDbConnection connection, int companyId, int orderId)
    {
        return connection.Query<ShopOrderLine>(Sql, new { companyId, orderId }).AsList();
    }
}
```

FILE: FindCustomerByEmail.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindCustomerByEmailQuery
{
    // NOT TRANSLATABLE FROM THE INPUT.
    //
    // The source maps ShopCustomer.Email with the custom type
    // "Shop.Infrastructure.EncryptedStringType, Shop.Infrastructure". NHibernate passes the
    // :email argument through that type before it compares it with the column, and passes the
    // column value through that type again when it builds the ShopCustomer. The source of the
    // type is not part of the input, so neither conversion can be reproduced here.
    //
    // Once the two conversions are known, the query is:
    //
    //   SELECT c.[CustomerId], c.[Name], c.[Email]
    //   FROM [{{schema}}].[ShopCustomers] AS c
    //   WHERE c.[Email] = @email
    //
    // with @email holding the converted (stored) form of the argument, and c.[Email]
    // converted back before it is assigned to ShopCustomer.Email.
    //
    // Comparing the plain argument with the stored column would silently return wrong rows,
    // so the method fails instead.
    public static List<ShopCustomer> FindCustomerByEmail(IDbConnection connection, string email)
    {
        throw new NotSupportedException(
            "FindCustomerByEmail cannot be translated: the column Email is mapped with the custom NHibernate type " +
            "'Shop.Infrastructure.EncryptedStringType, Shop.Infrastructure', whose implementation is not part of the input.");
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
        "FROM [{{schema}}].[ShopCustomers] AS c";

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
        "FROM [{{schema}}].[ShopProducts] AS p " +
        "WHERE p.[UnitPrice] > @minPrice";

    public static List<ShopProduct> FindProductsAbovePrice(IDbConnection connection, decimal minPrice)
    {
        return connection.Query<ShopProduct>(Sql, new { minPrice }).AsList();
    }
}
```

FILE: FindClearanceProducts.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindClearanceProductsQuery
{
    // NOT TRANSLATABLE FROM THE INPUT.
    //
    // The source runs session.GetNamedQuery("ShopProduct.Clearance"). Shop.hbm.xml, the only
    // mapping file of the input, defines no <query> or <sql-query> of that name, so the text
    // of the query is unknown. With the input as given, NHibernate itself fails with
    // "Named query not known: ShopProduct.Clearance".
    //
    // An invented WHERE clause would silently return wrong rows, so the method fails instead.
    // Once the text is known, its translation selects
    //   p.[ProductId], p.[ProductName], p.[Sku], p.[UnitPrice], p.[IsDiscontinued]
    //   FROM [{{schema}}].[ShopProducts] AS p
    // with the condition of the named query and the parameter @maxPrice.
    public static List<ShopProduct> FindClearanceProducts(IDbConnection connection, decimal maxPrice)
    {
        throw new NotSupportedException(
            "FindClearanceProducts cannot be translated: the named query 'ShopProduct.Clearance' is not defined in the input.");
    }
}
```

REPORT:
```json
{
  "model": "Claude, made by Anthropic (exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "NOT TRANSLATED - FindClearanceProducts: the source calls GetNamedQuery(\"ShopProduct.Clearance\"), but Shop.hbm.xml defines no named query of that name, so its text is not in the input. I did not invent a condition. The file exists with the expected signature (connection, maxPrice) and throws NotSupportedException. It needs the HQL or SQL of the named query to be completed.",
    "NOT TRANSLATED - FindCustomerByEmail: Email is mapped with the custom type Shop.Infrastructure.EncryptedStringType, whose source is not in the input. NHibernate infers the type of :email from c.Email, so it converts the argument through that type before comparing and converts the column back when reading. Neither conversion can be reproduced, and comparing the plain argument with the stored value would silently return wrong rows. The file exists with the expected signature (connection, email), contains the SQL skeleton as a comment and throws NotSupportedException.",
    "ShopCustomer.Email is kept as a string property. If a caller reads it with Dapper, it holds the raw stored value of the VARCHAR(200) column, not the value EncryptedStringType would return.",
    "The filter 'tenant' on ShopOrder is assumed not to be enabled. NHibernate filters are off unless session.EnableFilter is called, the repository code never calls it, and FindOrdersSince has no companyId parameter. FindOrdersSince therefore returns orders of all companies. If the surrounding application enables the filter on the session, the query additionally needs 'AND o.[CompanyId] = @companyId'.",
    "FindOrdersSince passes 'since' as DbType.DateTime2 through DynamicParameters. This assumes the source runs with an MsSql2008-or-later dialect and without sql_types.keep_datetime, where NHibernate's 'DateTime' type sends datetime2 with full tick precision. Dapper's default (datetime) would round the value to 1/300 s and can change the result of the >= comparison with the DATETIME2(3) column.",
    "Decimal arguments (minPrice) are sent with Dapper's default, i.e. with the precision and scale of the value itself. As far as I remember, NHibernate 5.7 declares decimal parameters with a default scale of 10. Results could then differ only for arguments with more than 10 decimal places.",
    "No ORDER BY is added, because the source queries have none. The order of the rows is whatever SQL Server returns, as in the source.",
    "FindCustomerNames returns Dapper's dynamic rows with the columns CustomerId (int) and Name (string), in place of the object[] rows of the source.",
    "Shop.hbm.xml has no file of its own in the translation, because Dapper has no mapping file. Its table names, schema and column names are carried by the SQL texts and by the property names of the entity classes in Shop.cs.",
    "Entity classes: 'virtual' was removed, since Dapper needs no proxies. Non-nullable string properties are initialised to string.Empty to avoid nullable warnings. Equals and GetHashCode of ShopOrder and ShopOrderLine are kept as in the input.",
    "Each query sits in a static class named <MethodName>Query, because a C# class cannot contain a method with its own name. The method names and parameter names are those of the source.",
    "Session behaviour of NHibernate (first-level cache, identity map, auto-flush) is not reproduced. Each method is a single read-only SELECT on the given connection."
  ]
}
```