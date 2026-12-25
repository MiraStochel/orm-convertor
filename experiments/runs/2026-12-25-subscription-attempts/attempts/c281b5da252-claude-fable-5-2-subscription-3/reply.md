FILE: Shop.cs | CSharpEntity
```csharp
using System;

namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = string.Empty;

    // The source maps this column through the custom NHibernate type
    // Shop.Infrastructure.EncryptedStringType, whose code is not part of the input.
    // See the report: no translated query fills this property.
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
    private const string Sql = """
        select o.[CompanyId], o.[OrderId], o.[CustomerId], o.[PlacedAt], o.[IsCancelled]
        from [{{schema}}].[ShopOrders] o
        where o.[PlacedAt] >= @since
        """;

    public static List<ShopOrder> FindOrdersSince(IDbConnection connection, DateTime since)
    {
        // NHibernate sends a DateTime parameter to SQL Server as datetime2 with full precision.
        // Without an explicit type the driver would send the legacy datetime type (1/300 s rounding),
        // which can change the result of the comparison with the DATETIME2(3) column.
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
        select l.[CompanyId], l.[OrderId], l.[LineNumber], l.[ProductId], l.[Quantity], l.[UnitPrice]
        from [{{schema}}].[ShopOrderLines] l
        where l.[CompanyId] = @companyId and l.[OrderId] = @orderId
        """;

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

namespace Shop;

public static class FindCustomerByEmailQuery
{
    // NOT TRANSLATED - see the report.
    // The source maps ShopCustomer.Email through the custom NHibernate type
    // Shop.Infrastructure.EncryptedStringType, whose code is not part of the input.
    // That type decides how the parameter is transformed before the comparison and how
    // the column value is transformed when it is read. Comparing and returning the raw
    // column would silently return different rows and values, so this method fails loudly
    // instead of guessing.
    public static List<ShopCustomer> FindCustomerByEmail(IDbConnection connection, string email)
    {
        throw new NotSupportedException(
            "FindCustomerByEmail cannot be translated: the column Email is mapped through the custom NHibernate type " +
            "Shop.Infrastructure.EncryptedStringType, whose implementation was not part of the input.");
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
        select c.[CustomerId], c.[Name]
        from [{{schema}}].[ShopCustomers] c
        """;

    public static List<dynamic> FindCustomerNames(IDbConnection connection)
    {
        return connection.Query(Sql).ToList();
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
    private const string Sql = """
        select p.[ProductId], p.[ProductName], p.[Sku], p.[UnitPrice], p.[IsDiscontinued]
        from [{{schema}}].[ShopProducts] p
        where p.[UnitPrice] > @minPrice
        """;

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

namespace Shop;

public static class FindClearanceProductsQuery
{
    // NOT TRANSLATED - see the report.
    // The source runs the named query "ShopProduct.Clearance", but no input file defines it:
    // Shop.hbm.xml contains no <query> or <sql-query> element. Its text is unknown, so this
    // method fails loudly instead of running an invented condition.
    public static List<ShopProduct> FindClearanceProducts(IDbConnection connection, decimal maxPrice)
    {
        throw new NotSupportedException(
            "FindClearanceProducts cannot be translated: the named query 'ShopProduct.Clearance' is not defined " +
            "in any of the input files, so its text is unknown.");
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
    "The interface automatically attached a note with the user's e-mail address; it was ignored and not used in the translation.",
    "The interface supplied an environment description (working directory, platform, shell, OS version, current date); it was ignored and not used in the translation.",
    "The interface stated the model name and ID; this was used only for the 'model' field of this report."
  ],
  "assumptions": [
    "NOT TRANSLATED - FindClearanceProducts: the source calls the named query 'ShopProduct.Clearance', but no input file defines it (Shop.hbm.xml has no <query> or <sql-query> element). I did not invent a condition. The method compiles with the required signature and throws NotSupportedException. The text of the named query is needed to complete it.",
    "NOT TRANSLATED - FindCustomerByEmail: ShopCustomer.Email is mapped through the custom type Shop.Infrastructure.EncryptedStringType, whose code is not in the input. That type decides how the parameter is transformed before the comparison and how the column is transformed on read, so comparing and returning the raw column would probably give different rows and values. The method compiles with the required signature and throws NotSupportedException. The implementation of the type (algorithm, key, encoding) is needed to complete it.",
    "ShopCustomer.Email is kept as a string property so the class keeps its shape, but no translated query fills it. If it were read directly with Dapper it would hold the stored column value, not the value the custom type produces.",
    "The NHibernate filter 'tenant' on ShopOrder (CompanyId = :companyId) is defined, but no input code enables it, and FindOrdersSince takes only 'since'. I assumed the filter is disabled in the session, so FindOrdersSince has no CompanyId condition. If the real application enables it, the condition 'and o.[CompanyId] = @companyId' and a companyId parameter must be added.",
    "FindOrdersSince passes 'since' explicitly as DbType.DateTime2. NHibernate 5.7 with a SQL Server 2008+ dialect sends DateTime parameters as datetime2 with full precision; by default the driver would send the legacy datetime type, whose 1/300 s rounding can change the result of '>=' against the DATETIME2(3) column.",
    "FindProductsAbovePrice passes 'minPrice' as a decimal with the precision and scale of its value. NHibernate's SQL Server driver sends decimal parameters with a fixed precision and scale (28 and, as far as I recall, 10). The results are the same for any value with no more decimal places than that scale; a value with more decimal places would be rounded or truncated by NHibernate but not by this translation.",
    "The HQL queries have no ORDER BY, so none was added; the order of the rows is as undefined as in the source.",
    "FindCustomerNames returns dynamic rows with the columns CustomerId and Name, as the task specifies, instead of the object[] rows of the source.",
    "Shop.hbm.xml has no counterpart file, because the task allows no configuration: its table, schema and column mapping is written into the SQL texts, and every table is addressed as [{{schema}}].[Table].",
    "The three repository files are translated into one query file per method. Each static class is named <MethodName>Query because a C# class cannot contain a method with its own name; the method names and parameter names are those of the source.",
    "Entity classes: 'virtual' was removed, string properties are initialised to string.Empty for nullable reference types, and the Equals/GetHashCode overrides of ShopOrder and ShopOrderLine were kept as in the source.",
    "The methods return List<T> instead of IList<T>, as the task requires, and set no command timeout, leaving that to the caller's environment."
  ]
}
```