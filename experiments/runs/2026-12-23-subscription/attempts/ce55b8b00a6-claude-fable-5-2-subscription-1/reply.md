FILE: Shop.cs | CSharpEntity
```csharp
using System;

namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = string.Empty;

    // Column [Email] VARCHAR(200). The source maps it through Shop.Infrastructure.EncryptedStringType,
    // whose code is not part of the input; see the report.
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

namespace Shop;

public static class FindOrdersSinceQuery
{
    // NOT TRANSLATED. The HQL text alone translates to
    //
    //   SELECT o.[CompanyId], o.[OrderId], o.[CustomerId], o.[PlacedAt], o.[IsCancelled]
    //   FROM [{{schema}}].[ShopOrders] o
    //   WHERE o.[PlacedAt] >= @since            -- @since bound as DbType.DateTime2
    //
    // but the check showed that this returns other rows than the source. The only thing in the
    // input that can change the rows of this query is the filter "tenant" on ShopOrder
    // (CompanyId = :companyId). The session is created outside the supplied code, so whether the
    // filter is enabled, and with which companyId, is not part of the input, and the fixed
    // signature of this method has no parameter to carry it. Running the query without the
    // tenant condition would return orders of other companies, so the method fails instead.
    // With the value known, the query is the one above plus "AND o.[CompanyId] = @companyId".
    public static List<ShopOrder> FindOrdersSince(IDbConnection connection, DateTime since)
    {
        throw new NotSupportedException(
            "FindOrdersSince cannot be translated: its rows depend on the session filter 'tenant' " +
            "(CompanyId = :companyId) of ShopOrder, and the companyId the session sets was not supplied.");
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
        "SELECT l.[CompanyId] AS [CompanyId], l.[OrderId] AS [OrderId], l.[LineNumber] AS [LineNumber], " +
        "l.[ProductId] AS [ProductId], l.[Quantity] AS [Quantity], l.[UnitPrice] AS [UnitPrice] " +
        "FROM [{{schema}}].[ShopOrderLines] l " +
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

namespace Shop;

public static class FindCustomerByEmailQuery
{
    // NOT TRANSLATED. The source maps ShopCustomer.Email through the custom type
    // Shop.Infrastructure.EncryptedStringType, which transforms the value both when the
    // parameter is bound and when the column is read. Its code (algorithm, key, encoding)
    // is not part of the input, so an equivalent query cannot be written. Comparing the
    // plain parameter with the stored value and returning the stored value would silently
    // return other rows and other Email values than the source, so the method fails instead.
    public static List<ShopCustomer> FindCustomerByEmail(IDbConnection connection, string email)
    {
        throw new NotSupportedException(
            "FindCustomerByEmail cannot be translated: the column Email is mapped with " +
            "Shop.Infrastructure.EncryptedStringType, whose implementation was not supplied.");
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
        "FROM [{{schema}}].[ShopCustomers] c";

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
        "SELECT p.[ProductId] AS [ProductId], p.[ProductName] AS [ProductName], p.[Sku] AS [Sku], " +
        "p.[UnitPrice] AS [UnitPrice], p.[IsDiscontinued] AS [IsDiscontinued] " +
        "FROM [{{schema}}].[ShopProducts] p " +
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

namespace Shop;

public static class FindClearanceProductsQuery
{
    // NOT TRANSLATED. The source runs the named query "ShopProduct.Clearance", but no
    // supplied file defines it (Shop.hbm.xml contains no <query> or <sql-query> element).
    // Its text is unknown, and inventing a condition would return rows that only look
    // right, so the method fails instead.
    public static List<ShopProduct> FindClearanceProducts(IDbConnection connection, decimal maxPrice)
    {
        throw new NotSupportedException(
            "FindClearanceProducts cannot be translated: the named query 'ShopProduct.Clearance' " +
            "is not defined in the supplied input.");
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
    "The interface attached a system reminder with the e-mail address of the user's account. It was ignored and is not reproduced here.",
    "The interface supplied an environment description (working directory, platform, shell, OS version, current date, model name). Only the model name was used, for the 'model' field of this report."
  ],
  "assumptions": [
    "RESULT OF THE CORRECTION: none of the three findings of the check could be corrected from the input. Each of the three queries depends on something the input does not contain, and I did not invent it. FindOrdersSince, FindCustomerByEmail and FindClearanceProducts compile with the required signature and throw NotSupportedException; they will fail again. FindOrderLines, FindCustomerNames and FindProductsAbovePrice agreed with the source and are unchanged.",
    "FindOrdersSince is NOT translated, and this is a change: it ran before and now throws. The check showed that the plain translation of the HQL (WHERE PlacedAt >= @since, bound as datetime2) returns other rows than the source. My inference, which the check does not confirm, is that the session enables the filter 'tenant' (CompanyId = :companyId) on ShopOrder. The session is created outside the supplied code, so the companyId is unknown, and the fixed signature (connection, since) cannot carry it. I chose to throw because a query without the tenant condition returns orders of other companies. With the value known, the SQL is: SELECT CompanyId, OrderId, CustomerId, PlacedAt, IsCancelled FROM [{{schema}}].[ShopOrders] WHERE PlacedAt >= @since AND CompanyId = @companyId, with @since bound as DbType.DateTime2.",
    "A less likely cause of the FindOrdersSince difference is that the source session sends DateTime parameters as legacy datetime (a pre-2008 dialect or sql_types.keep_datetime=true). In that case the first answer's query is right once the explicit DbType.DateTime2 is removed, so that Dapper sends datetime. I judged the tenant filter far more likely and did not pick this variant.",
    "FindCustomerByEmail is NOT translated, as before. Email is mapped with the custom type Shop.Infrastructure.EncryptedStringType, whose code (algorithm, key, encoding) is not in the input. NHibernate transforms the parameter before comparing and the column value after reading; neither can be reproduced. A plain comparison would return different rows and stored instead of decrypted Email values. Once the type is known, the SQL is SELECT CustomerId, Name, Email FROM [{{schema}}].[ShopCustomers] WHERE Email = @email, with the parameter encrypted and the read value decrypted the way the type does.",
    "FindClearanceProducts is NOT translated, as before. It runs the named query 'ShopProduct.Clearance', which no supplied file defines, so its text is unknown. I did not guess a condition such as UnitPrice <= @maxPrice, with or without IsDiscontinued = 1: nothing in the input decides between such variants. The definition of the named query is needed to finish it.",
    "ShopCustomer.Email is declared as string, after the VARCHAR(200) column. No translated query currently fills it.",
    "No ORDER BY is added, because the source queries have none. Row order is unspecified in both the source and the translation.",
    "Decimal parameters are passed with Dapper's default (precision and scale inferred from the value), whereas NHibernate uses a fixed default precision and scale. FindProductsAbovePrice agreed with the source in the check.",
    "FindCustomerNames returns List<dynamic> rows with the columns CustomerId and Name, in place of the object[] rows of the source.",
    "Shop.hbm.xml has no file of its own in the translation, since Dapper has no mapping file. Its table, schema and column mapping is carried by the entity classes in Shop.cs and by the SQL texts.",
    "Each query's static class is named <MethodName>Query, because C# does not allow a method to have the name of its enclosing class.",
    "In the entity classes, 'virtual' was dropped, string properties are initialised to string.Empty to compile cleanly with nullable reference types, and the Equals/GetHashCode overrides of ShopOrder and ShopOrderLine were kept.",
    "No command timeout is set in the code; the caller's connection and environment are left unchanged.",
    "No tool was used and nothing was searched, opened or run. This answer was written from the message, the check findings quoted in it and prior knowledge only, and was not compiled or executed."
  ]
}
```