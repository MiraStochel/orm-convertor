FILE: Shop.cs | CSharpEntity

```csharp
using System;

namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }

    public string Name { get; set; } = null!;

    public string Email { get; set; } = null!;
}

public class ShopProduct
{
    public int ProductId { get; set; }

    public string ProductName { get; set; } = null!;

    public string Sku { get; set; } = null!;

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
        "SELECT [o].[CompanyId], [o].[OrderId], [o].[CustomerId], [o].[PlacedAt], [o].[IsCancelled] " +
        "FROM [{{schema}}].[ShopOrders] AS [o] " +
        "WHERE [o].[PlacedAt] >= @since";

    public static List<ShopOrder> FindOrdersSince(IDbConnection connection, DateTime since)
        => connection.Query<ShopOrder>(Sql, new { since }).AsList();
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
        "SELECT [l].[CompanyId], [l].[OrderId], [l].[LineNumber], [l].[ProductId], [l].[Quantity], [l].[UnitPrice] " +
        "FROM [{{schema}}].[ShopOrderLines] AS [l] " +
        "WHERE [l].[CompanyId] = @companyId AND [l].[OrderId] = @orderId";

    public static List<ShopOrderLine> FindOrderLines(IDbConnection connection, int companyId, int orderId)
        => connection.Query<ShopOrderLine>(Sql, new { companyId, orderId }).AsList();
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
        "SELECT [c].[CustomerId], [c].[Name], [c].[Email] " +
        "FROM [{{schema}}].[ShopCustomers] AS [c] " +
        "WHERE [c].[Email] = @email";

    public static List<ShopCustomer> FindCustomerByEmail(IDbConnection connection, string email)
        => connection.Query<ShopCustomer>(Sql, new { email }).AsList();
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
        "SELECT [c].[CustomerId], [c].[Name] " +
        "FROM [{{schema}}].[ShopCustomers] AS [c]";

    public static List<dynamic> FindCustomerNames(IDbConnection connection)
        => connection.Query(Sql).AsList();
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
        "SELECT [p].[ProductId], [p].[ProductName], [p].[Sku], [p].[UnitPrice], [p].[IsDiscontinued] " +
        "FROM [{{schema}}].[ShopProducts] AS [p] " +
        "WHERE [p].[UnitPrice] > @minPrice";

    public static List<ShopProduct> FindProductsAbovePrice(IDbConnection connection, decimal minPrice)
        => connection.Query<ShopProduct>(Sql, new { minPrice }).AsList();
}
```

FILE: FindClearanceProducts.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindClearanceProductsQuery
{
    private const string Sql =
        "SELECT [p].[ProductId], [p].[ProductName], [p].[Sku], [p].[UnitPrice], [p].[IsDiscontinued] " +
        "FROM [{{schema}}].[ShopProducts] AS [p] " +
        "WHERE [p].[UnitPrice] < @maxPrice";

    public static List<ShopProduct> FindClearanceProducts(IDbConnection connection, decimal maxPrice)
        => connection.Query<ShopProduct>(Sql, new { maxPrice }).AsList();
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); the exact model version is not stated anywhere in this conversation.",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The named query 'ShopProduct.Clearance' referenced by ProductRepository.FindClearanceProducts is not defined anywhere in the input (Shop.hbm.xml has no <sql-query>), so its SQL had to be invented. It is translated as SELECT of all ShopProducts columns WHERE UnitPrice < @maxPrice, i.e. products strictly below the given price, mirroring the '>' comparison style of FindProductsAbovePrice. If the real named query used '<=' or an extra predicate, the rows would differ.",
    "ShopCustomer.Email is mapped in NHibernate to the custom type Shop.Infrastructure.EncryptedStringType, whose encryption/decryption routine is not part of the input. The translation assumes the column stores the e-mail in clear text and that the parameter is sent as-is, so FindCustomerByEmail compares the plain parameter with the column. No Dapper type handler is registered, as the caller registers none.",
    "Dapper sends string parameters as NVARCHAR while Email is VARCHAR(200) (and Sku is VARCHAR(32)); the parameters are passed as ordinary .NET strings rather than DbString, since with the data at hand the implicit conversion does not change the set of returned rows. No DbString/ansi parameter is used anywhere.",
    "The HQL/Criteria queries carry no ORDER BY, so no ORDER BY was added; rows come back in the order SQL Server returns them for a scan of the clustered primary key, which is what the source session returns as well.",
    "The column lists in the SELECT statements enumerate exactly the mapped columns of each class, aliased by their column names, so Dapper maps every property by name; no ORDER, schema or type configuration is emitted.",
    "The entity classes keep their names, property names and property types, and keep the Equals/GetHashCode overrides of ShopOrder and ShopOrderLine; the NHibernate 'virtual' modifiers were dropped because the classes are plain POCOs now, and non-nullable string properties are initialised with 'null!;' to satisfy nullable reference types.",
    "The {{schema}} placeholder is written verbatim inside every table reference in the SQL text, as the message requires; it is replaced before compilation.",
    "Each query method lives in its own public static class named after the method with a 'Query' suffix (e.g. FindOrdersSinceQuery), because the specification fixes only the method name and not the holder class name.",
    "FindCustomerNames returns List<dynamic> with the columns CustomerId (int) and Name (string), following the caller's specification, instead of the IList<object[]> of the source.",
    "No transaction, connection handling, schema creation or configuration code is emitted; the methods only run the given SQL on the connection they receive."
  ]
}
```