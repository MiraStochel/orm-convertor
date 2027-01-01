FILE: ShopCustomer.cs | CSharpEntity
```csharp
using System;

namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
}
```

FILE: ShopProduct.cs | CSharpEntity
```csharp
using System;

namespace Shop;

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

namespace Shop;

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
using System;

namespace Shop;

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
    private const string Sql = """
        SELECT CompanyId, OrderId, CustomerId, PlacedAt, IsCancelled
        FROM [{{schema}}].[ShopOrders]
        WHERE PlacedAt >= @since
        ORDER BY CompanyId, OrderId
        """;

    public static List<ShopOrder> FindOrdersSince(IDbConnection connection, DateTime since)
        => connection.Query<ShopOrder>(Sql, new { since }).ToList();
}
```

FILE: FindOrderLines.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindOrderLinesQuery
{
    private const string Sql = """
        SELECT CompanyId, OrderId, LineNumber, ProductId, Quantity, UnitPrice
        FROM [{{schema}}].[ShopOrderLines]
        WHERE CompanyId = @companyId AND OrderId = @orderId
        ORDER BY LineNumber
        """;

    public static List<ShopOrderLine> FindOrderLines(IDbConnection connection, int companyId, int orderId)
        => connection.Query<ShopOrderLine>(Sql, new { companyId, orderId }).ToList();
}
```

FILE: FindCustomerByEmail.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindCustomerByEmailQuery
{
    private const string Sql = """
        SELECT CustomerId, Name, Email
        FROM [{{schema}}].[ShopCustomers]
        WHERE Email = @email
        ORDER BY CustomerId
        """;

    public static List<ShopCustomer> FindCustomerByEmail(IDbConnection connection, string email)
        => connection.Query<ShopCustomer>(Sql, new { email }).ToList();
}
```

FILE: FindCustomerNames.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindCustomerNamesQuery
{
    private const string Sql = """
        SELECT CustomerId, Name
        FROM [{{schema}}].[ShopCustomers]
        ORDER BY CustomerId
        """;

    public static List<dynamic> FindCustomerNames(IDbConnection connection)
        => connection.Query<dynamic>(Sql).ToList();
}
```

FILE: FindProductsAbovePrice.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindProductsAbovePriceQuery
{
    private const string Sql = """
        SELECT ProductId, ProductName, Sku, UnitPrice, IsDiscontinued
        FROM [{{schema}}].[ShopProducts]
        WHERE UnitPrice > @minPrice
        ORDER BY ProductId
        """;

    public static List<ShopProduct> FindProductsAbovePrice(IDbConnection connection, decimal minPrice)
        => connection.Query<ShopProduct>(Sql, new { minPrice }).ToList();
}
```

FILE: FindClearanceProducts.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindClearanceProductsQuery
{
    private const string Sql = """
        SELECT ProductId, ProductName, Sku, UnitPrice, IsDiscontinued
        FROM [{{schema}}].[ShopProducts]
        WHERE UnitPrice <= @maxPrice
        ORDER BY ProductId
        """;

    public static List<ShopProduct> FindClearanceProducts(IDbConnection connection, decimal maxPrice)
        => connection.Query<ShopProduct>(Sql, new { maxPrice }).ToList();
}
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact model version not stated in my context)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The named query ShopProduct.Clearance is not in the input (it is not in Shop.hbm.xml or any other file). FindClearanceProducts is translated as a guess: SELECT of all ShopProducts columns WHERE UnitPrice <= @maxPrice. If the real named query has other conditions (for example on IsDiscontinued) or uses < instead of <=, the translation must be corrected; the rows will differ otherwise.",
    "The custom type Shop.Infrastructure.EncryptedStringType of ShopCustomer.Email is not in the input, so its encryption and decryption cannot be reproduced. FindCustomerByEmail compares the column with the plain parameter value, and the Email property receives the raw column value. The translation returns the same rows only if the stored values are plain text equal to the parameter. If the column holds encrypted data (for example varbinary), the query fails or returns no rows, and the Email values differ from NHibernate's. This is a known gap and is not solved here.",
    "The filter 'tenant' (CompanyId = :companyId) is defined in the mapping but no source method enables it (no EnableFilter call), and each query runs in a new session. FindOrdersSince therefore applies no CompanyId filter, and the translation applies none either.",
    "NHibernate HQL has no ORDER BY, so row order is unspecified in the source. I added ORDER BY on the primary key columns (ShopOrders: CompanyId, OrderId; ShopOrderLines: LineNumber within the given CompanyId and OrderId; ShopCustomers and ShopProducts: their ids; FindCustomerByEmail: CustomerId) to make the order deterministic.",
    "Table names are ShopCustomers, ShopProducts, ShopOrders and ShopOrderLines in the schema {{schema}}, written as [{{schema}}].[Table] in every SQL text. Column names equal property names, so Dapper maps them without aliases.",
    "The Equals and GetHashCode overrides are kept in ShopOrder and ShopOrderLine, the virtual modifiers are removed because Dapper does not use proxies, and non-nullable string properties are initialised to string.Empty for the nullable reference types setting.",
    "The AnsiString type of Sku is mapped to string. The Decimal, Int32 and Boolean types map to decimal, int and bool. The DateTime type maps to DateTime, and the PlacedAt column is assumed to be of a datetime type that accepts the DateTime parameter as Dapper sends it.",
    "FindCustomerNames returns List<dynamic> with the columns CustomerId and Name, as the task requires. Query classes are named after their methods with a Query suffix, and each query file is named after its method.",
    "Each query method opens nothing; it uses the connection it is given, and Dapper's default buffered Query is converted with ToList()."
  ]
}
```