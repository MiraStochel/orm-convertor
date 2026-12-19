FILE: ShopCustomer.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopCustomers", Schema = "{{schema}}")]
public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
}
```

FILE: ShopProduct.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopProducts", Schema = "{{schema}}")]
public class ShopProduct
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public bool IsDiscontinued { get; set; }
}
```

FILE: ShopOrder.cs | CSharpEntity
```csharp
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopOrders", Schema = "{{schema}}")]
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
```

FILE: ShopOrderLine.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopOrderLines", Schema = "{{schema}}")]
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
    private const string Sql = """
        SELECT CompanyId, OrderId, CustomerId, PlacedAt, IsCancelled
        FROM {{schema}}.ShopOrders
        WHERE PlacedAt >= @since
        """;

    public static List<ShopOrder> FindOrdersSince(IDbConnection connection, DateTime since)
        => connection.Query<ShopOrder>(Sql, new { since }).ToList();
}
```

FILE: FindOrderLines.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindOrderLinesQuery
{
    private const string Sql = """
        SELECT CompanyId, OrderId, LineNumber, ProductId, Quantity, UnitPrice
        FROM {{schema}}.ShopOrderLines
        WHERE CompanyId = @companyId AND OrderId = @orderId
        """;

    public static List<ShopOrderLine> FindOrderLines(IDbConnection connection, int companyId, int orderId)
        => connection.Query<ShopOrderLine>(Sql, new { companyId, orderId }).ToList();
}
```

FILE: FindCustomerByEmail.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindCustomerByEmailQuery
{
    private const string Sql = """
        SELECT CustomerId, Name, Email
        FROM {{schema}}.ShopCustomers
        WHERE Email = @email
        """;

    public static List<ShopCustomer> FindCustomerByEmail(IDbConnection connection, string email)
        => connection.Query<ShopCustomer>(Sql, new { email }).ToList();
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
        SELECT CustomerId, Name
        FROM {{schema}}.ShopCustomers
        """;

    public static List<dynamic> FindCustomerNames(IDbConnection connection)
        => connection.Query(Sql).ToList();
}
```

FILE: FindProductsAbovePrice.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindProductsAbovePriceQuery
{
    private const string Sql = """
        SELECT ProductId, ProductName, Sku, UnitPrice, IsDiscontinued
        FROM {{schema}}.ShopProducts
        WHERE UnitPrice > @minPrice
        """;

    public static List<ShopProduct> FindProductsAbovePrice(IDbConnection connection, decimal minPrice)
        => connection.Query<ShopProduct>(Sql, new { minPrice }).ToList();
}
```

FILE: FindClearanceProducts.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindClearanceProductsQuery
{
    private const string Sql = """
        SELECT ProductId, ProductName, Sku, UnitPrice, IsDiscontinued
        FROM {{schema}}.ShopProducts
        WHERE UnitPrice <= @maxPrice
        """;

    public static List<ShopProduct> FindClearanceProducts(IDbConnection connection, decimal maxPrice)
        => connection.Query<ShopProduct>(Sql, new { maxPrice }).ToList();
}
```

REPORT:

```json
{
  "model": "Claude, made by Anthropic (exact model version not stated in this conversation)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The named query 'ShopProduct.Clearance' is not part of the input. Its body is assumed to be: select products whose UnitPrice <= @maxPrice (inclusive bound, no other condition). If the real named query has other conditions or a different bound, FindClearanceProducts returns different rows.",
    "The Email property is mapped with the custom type Shop.Infrastructure.EncryptedStringType, whose source is not provided. The translation neither encrypts nor decrypts. FindCustomerByEmail compares the raw column with the raw parameter, and Email holds the raw stored value. This matches NHibernate only if the column stores the plain value; if it stores ciphertext, the query finds no rows and the Email values differ. This cannot be reproduced without the type's source.",
    "The filter 'tenant' (CompanyId = :companyId) is defined on ShopOrder but no EnableFilter call exists in the input. The translation applies no CompanyId filter to FindOrdersSince, which therefore returns orders of all companies, as the input does.",
    "Table and schema: every table is written as {{schema}}.<TableName> in the SQL text and in a System.ComponentModel.DataAnnotations.Schema Table attribute on each entity. The hbm.xml mapping has no Dapper counterpart and is otherwise not translated; its composite keys have no effect on Dapper.",
    "Column names in the SQL equal the property names, as the mapping gives them, so Dapper maps columns to properties by name (case-insensitive). Dapper parameters are the anonymous-object properties with the names of the source method's parameters.",
    "HQL select-list and entity loading are assumed to produce the same rows as the SQL: no aliasing, no joins, and no ordering (the input has no ORDER BY, so row order is not guaranteed in either version).",
    "Parameter SQL types are inferred differently by NHibernate and Dapper (for example decimal precision and scale, nvarchar length). Comparisons are assumed to give the same results for the data at hand.",
    "The entity classes drop 'virtual' (it served NHibernate proxies) and keep the Equals and GetHashCode overrides of ShopOrder and ShopOrderLine. Non-nullable string properties are initialised to string.Empty to satisfy nullable reference types.",
    "FindCustomerNames returns List<dynamic> rows with the members CustomerId and Name, from the query 'SELECT CustomerId, Name FROM {{schema}}.ShopCustomers'.",
    "Query files repeat the implicit usings System, System.Collections.Generic and System.Linq where they are used. These duplicates are assumed to be harmless to the build.",
    "Query classes are named <Method>Query and each is placed in a file named <Method>.cs; the methods keep the source names.",
    "Each query runs on the open connection given by the caller; no transaction, no session flush and no NHibernate change tracking are modelled. The comparison is on returned rows only."
  ]
}
```