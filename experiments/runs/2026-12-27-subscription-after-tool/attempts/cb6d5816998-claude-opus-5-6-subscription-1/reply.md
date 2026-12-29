FILE: ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }

    public string Name { get; set; }

    public string Email { get; set; }

}
```

FILE: ShopProduct.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopProduct
{
    public int ProductId { get; set; }

    public string ProductName { get; set; }

    public string Sku { get; set; }

    public decimal UnitPrice { get; set; }

    public bool IsDiscontinued { get; set; }

}
```

FILE: ShopOrder.cs | CSharpEntity
```csharp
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

FILE: FindOrdersSinceQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Shop;

public static class FindOrdersSinceQuery
{
public static List<ShopOrder> FindOrdersSince(IDbConnection connection, DateTime since)
{
    // Sent as datetime2: the default, datetime, would round the value to 1/300 s
    // and could miss rows at the boundary of the DATETIME2(3) column.
    var parameters = new DynamicParameters();
    parameters.Add("since", since, DbType.DateTime2);

    // The source mapping declares the filter "tenant" (CompanyId = :companyId) on ShopOrder.
    // It applies only in a session that enables it, and the source code enables it nowhere.
    return connection.Query<ShopOrder>(
        """
        SELECT o.CompanyId, o.OrderId, o.CustomerId, o.PlacedAt, o.IsCancelled
        FROM {{schema}}.ShopOrders AS o
        WHERE o.PlacedAt >= @since
        """, parameters).ToList();
}
}
```

FILE: FindOrderLinesQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Shop;

public static class FindOrderLinesQuery
{
public static List<ShopOrderLine> FindOrderLines(IDbConnection connection, int companyId, int orderId)
{
    return connection.Query<ShopOrderLine>(
        """
        SELECT *
        FROM {{schema}}.ShopOrderLines AS l
        WHERE l.CompanyId = @companyId AND l.OrderId = @orderId
        """, new { companyId, orderId }).ToList();
}
}
```

FILE: FindCustomerNamesQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Shop;

public static class FindCustomerNamesQuery
{
public static List<dynamic> FindCustomerNames(IDbConnection connection)
{
    return connection.Query(
        """
        SELECT c.CustomerId, c.Name
        FROM {{schema}}.ShopCustomers AS c
        """).ToList();
}
}
```

FILE: FindProductsAbovePriceQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Shop;

public static class FindProductsAbovePriceQuery
{
public static List<ShopProduct> FindProductsAbovePrice(IDbConnection connection, decimal minPrice)
{
    return connection.Query<ShopProduct>(
        """
        SELECT *
        FROM {{schema}}.ShopProducts AS p
        WHERE p.UnitPrice > @minPrice
        """, new { minPrice }).ToList();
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
    "The message itself supplied the translation of the rule-based program (tool 2.5.1), its records and the notes on its test run; the translation was completed from them.",
    "The interface supplied a system prompt with general agent instructions, a description of the environment (working directory, operating system, shell, date) and the e-mail address of the user. None of it was used for the translation."
  ],
  "assumptions": [
    "NOT TRANSLATED - FindCustomerByEmail: the property ShopCustomer.Email is mapped with the custom type 'Shop.Infrastructure.EncryptedStringType, Shop.Infrastructure', which converts the value between the column and the object. The input does not hold that class, so its algorithm, key and encoding are unknown. Comparing the column with the plain parameter would probably match no row, and any row returned would carry the stored value in Email instead of the converted one. No file was written, because such a query would look correct and return wrong results. Needed: the source of EncryptedStringType and its key configuration; the method would then convert the parameter before the comparison and convert Email back after the read (if the encryption is not deterministic, the comparison cannot be made in SQL this way).",
    "NOT TRANSLATED - FindClearanceProducts: the method runs the named query 'ShopProduct.Clearance', and no input file defines it; Shop.hbm.xml holds no <query> or <sql-query> element. Only its parameter maxPrice and its result ShopProduct are known. A condition such as IsDiscontinued = 1 AND UnitPrice <= @maxPrice would be a guess from the names, so no file was written. Needed: the definition of the named query.",
    "FindOrdersSince: the filter 'tenant' (CompanyId = :companyId) of ShopOrder applies in NHibernate only in a session that calls EnableFilter. No input file does so, the filter definition has no default condition, and the source method has no companyId parameter, so the query is written without the filter and returns the orders of all companies. If the application enables the filter outside the given input, this query returns rows of other tenants and needs the condition o.CompanyId = @companyId with an additional parameter.",
    "FindOrdersSince: the parameter since is sent as DbType.DateTime2, on the assumption that the source runs with a SQL Server 2008 or later dialect of NHibernate, which sends DateTime values as datetime2. Without the explicit type the value would be sent as datetime and rounded to 1/300 s, which can change the result at the boundary of the DATETIME2(3) column.",
    "FindOrderLines, FindCustomerNames and FindProductsAbovePrice stay as the program wrote them. The mapping of ShopOrderLine carries no filter, and FindCustomerNames does not read Email, so neither missing part of the input affects them.",
    "The entity classes stay as the program wrote them. The Equals and GetHashCode overrides of ShopOrder and ShopOrderLine are not in them; no query depends on them, but code that compares these objects by key would.",
    "ShopCustomer.Email is kept as a string property; anything that reads the column directly with Dapper receives the stored, unconverted value.",
    "The files SqlQuery.sql, SqlQuery2.sql and SqlQuery3.sql of the program are left out: the task allows only the roles CSharpEntity and CSharpQuery, and their SQL texts stand unchanged in the corresponding query files.",
    "No source query states an order, so the order of the returned rows is not defined in the translation either.",
    "Nothing was compiled or run for this answer."
  ]
}
```