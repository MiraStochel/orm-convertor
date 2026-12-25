FILE: Shop.cs | CSharpEntity
```csharp
using System;

namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; }
    public string Email { get; set; }
}

public class ShopProduct
{
    public int ProductId { get; set; }
    public string ProductName { get; set; }
    public string Sku { get; set; }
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
}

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
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindOrdersSinceQuery
{
    // The mapping declares a "tenant" filter (CompanyId = :companyId) on ShopOrder.
    // The input never enables it, so it is not applied here. If the application enables
    // it on its sessions, this query needs the additional CompanyId predicate.
    public static List<ShopOrder> FindOrdersSince(IDbConnection connection, DateTime since)
    {
        const string sql = @"
            SELECT o.CompanyId, o.OrderId, o.CustomerId, o.PlacedAt, o.IsCancelled
            FROM {{schema}}.ShopOrders AS o
            WHERE o.PlacedAt >= @since";

        // Sent as datetime2: Dapper's default for DateTime is datetime, which rounds the value.
        var parameters = new DynamicParameters();
        parameters.Add("since", since, DbType.DateTime2);

        return connection.Query<ShopOrder>(sql, parameters).ToList();
    }
}
```

FILE: FindOrderLinesQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindOrderLinesQuery
{
    public static List<ShopOrderLine> FindOrderLines(IDbConnection connection, int companyId, int orderId)
    {
        const string sql = @"
            SELECT l.CompanyId, l.OrderId, l.LineNumber, l.ProductId, l.Quantity, l.UnitPrice
            FROM {{schema}}.ShopOrderLines AS l
            WHERE l.CompanyId = @companyId AND l.OrderId = @orderId";

        return connection.Query<ShopOrderLine>(sql, new { companyId, orderId }).ToList();
    }
}
```

FILE: FindCustomerByEmailQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindCustomerByEmailQuery
{
    // INCOMPLETE: the source maps Email with Shop.Infrastructure.EncryptedStringType, whose
    // code is not part of the input. Its conversion is not reproduced: the parameter is compared
    // with the stored column value as it is, and Email is returned as it is stored.
    // If the column holds encrypted text, encrypt the parameter and decrypt Email here.
    public static List<ShopCustomer> FindCustomerByEmail(IDbConnection connection, string email)
    {
        const string sql = @"
            SELECT c.CustomerId, c.Name, c.Email
            FROM {{schema}}.ShopCustomers AS c
            WHERE c.Email = @email";

        return connection.Query<ShopCustomer>(
            sql,
            new { email = new DbString { Value = email, IsAnsi = true } }).ToList();
    }
}
```

FILE: FindCustomerNamesQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindCustomerNamesQuery
{
    public static List<dynamic> FindCustomerNames(IDbConnection connection)
    {
        const string sql = @"
            SELECT c.CustomerId AS CustomerId, c.Name AS Name
            FROM {{schema}}.ShopCustomers AS c";

        return connection.Query(sql).ToList();
    }
}
```

FILE: FindProductsAbovePriceQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindProductsAbovePriceQuery
{
    public static List<ShopProduct> FindProductsAbovePrice(IDbConnection connection, decimal minPrice)
    {
        const string sql = @"
            SELECT p.ProductId, p.ProductName, p.Sku, p.UnitPrice, p.IsDiscontinued
            FROM {{schema}}.ShopProducts AS p
            WHERE p.UnitPrice > @minPrice";

        return connection.Query<ShopProduct>(sql, new { minPrice }).ToList();
    }
}
```

FILE: FindClearanceProductsQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindClearanceProductsQuery
{
    // GUESSED: the source runs the named query "ShopProduct.Clearance", whose text is not part
    // of the input. The WHERE clause below is inferred from the names only (discontinued products
    // up to maxPrice). Replace it with the predicate of the real named query.
    public static List<ShopProduct> FindClearanceProducts(IDbConnection connection, decimal maxPrice)
    {
        const string sql = @"
            SELECT p.ProductId, p.ProductName, p.Sku, p.UnitPrice, p.IsDiscontinued
            FROM {{schema}}.ShopProducts AS p
            WHERE p.IsDiscontinued = 1 AND p.UnitPrice <= @maxPrice";

        return connection.Query<ShopProduct>(sql, new { maxPrice }).ToList();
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
    "The interface supplied a system prompt with general agent instructions and environment details (working directory, platform, shell, OS version, model name, current date); not used for the translation, except the model name in this report.",
    "The interface supplied the user's account e-mail address; not used."
  ],
  "assumptions": [
    "UNRESOLVED - FindClearanceProducts: the named query 'ShopProduct.Clearance' is defined neither in Shop.hbm.xml nor in any other input file. Its predicate is a guess from the names: IsDiscontinued = 1 AND UnitPrice <= @maxPrice. The real query may use another condition, a strict comparison or an ordering; the result must be checked against its definition.",
    "UNRESOLVED - ShopCustomer.Email: the mapping uses the custom type Shop.Infrastructure.EncryptedStringType, whose code (algorithm, key, encoding, SQL type) is not in the input. The translation applies no encryption or decryption: FindCustomerByEmail compares the parameter with the stored value and returns Email as stored. If the column holds encrypted text, the query will not find a customer by a plain-text address and any Email it returns is the encrypted text. The type's conversion must be added for equivalence.",
    "UNRESOLVED - tenant filter: the mapping attaches the filter 'tenant' (CompanyId = :companyId) to ShopOrder. NHibernate filters are off until a session enables them, and no input file does so, so FindOrdersSince applies no tenant condition and returns the orders of all companies. If the application enables the filter where it opens its sessions, the predicate CompanyId = @companyId and a source for its value must be added, otherwise rows of other tenants are returned. The filter is attached only to ShopOrder, so the other queries are not affected.",
    "The email parameter is sent as an ANSI string (varchar) to match the VARCHAR(200) column; the SQL type the custom type declares is unknown.",
    "The since parameter is sent as datetime2, because Dapper's default of datetime would round the value and could change the comparison with the DATETIME2(3) column.",
    "The source queries have no ORDER BY, so the translation adds none and the row order is unspecified.",
    "The Equals and GetHashCode overrides and the virtual modifiers of the entities were dropped, as in the worked example: they serve NHibernate identity and proxies and do not affect the rows returned. Code that compares ShopOrder or ShopOrderLine instances by key would need the overrides back.",
    "The repository classes were replaced by one static class per query, named after the method with the suffix Query. Shop.hbm.xml has no file of its own in the answer; its table and column names are in the SQL texts.",
    "The code was neither compiled nor run."
  ]
}
```