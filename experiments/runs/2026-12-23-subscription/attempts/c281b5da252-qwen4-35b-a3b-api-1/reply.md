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
using System.Linq;
using Dapper;

namespace Shop;

public static class FindOrdersSinceQuery
{
    public static List<ShopOrder> FindOrdersSince(IDbConnection connection, DateTime since)
    {
        const string sql =
            "select CompanyId, OrderId, CustomerId, PlacedAt, IsCancelled " +
            "from {{schema}}.ShopOrders " +
            "where PlacedAt >= @since";

        return connection.Query<ShopOrder>(sql, new { since }).ToList();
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
            "select CompanyId, OrderId, LineNumber, ProductId, Quantity, UnitPrice " +
            "from {{schema}}.ShopOrderLines " +
            "where CompanyId = @companyId and OrderId = @orderId";

        return connection.Query<ShopOrderLine>(sql, new { companyId, orderId }).ToList();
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
        const string sql =
            "select CustomerId, Name, Email " +
            "from {{schema}}.ShopCustomers " +
            "where Email = @email";

        return connection.Query<ShopCustomer>(sql, new { email }).ToList();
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
            "select CustomerId, Name " +
            "from {{schema}}.ShopCustomers";

        return connection.Query(sql).ToList();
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
            "select ProductId, ProductName, Sku, UnitPrice, IsDiscontinued " +
            "from {{schema}}.ShopProducts " +
            "where UnitPrice > @minPrice";

        return connection.Query<ShopProduct>(sql, new { minPrice }).ToList();
    }
}
```

FILE: FindClearanceProducts.cs | CSharpQuery

```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindClearanceProductsQuery
{
    public static List<ShopProduct> FindClearanceProducts(IDbConnection connection, decimal maxPrice)
    {
        const string sql =
            "select ProductId, ProductName, Sku, UnitPrice, IsDiscontinued " +
            "from {{schema}}.ShopProducts " +
            "where IsDiscontinued = 1 and UnitPrice <= @maxPrice";

        return connection.Query<ShopProduct>(sql, new { maxPrice }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Qwen3-Coder",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The named query \"ShopProduct.Clearance\" referenced by ProductRepository.FindClearanceProducts is not part of the input, so its body had to be assumed: clearance products are taken to be discontinued products whose UnitPrice is at most :maxPrice (IsDiscontinued = 1 and UnitPrice <= @maxPrice).",
    "The Email property is mapped in the input with a custom Hibernate type (Shop.Infrastructure.EncryptedStringType). That assembly is not available and the caller registers no type handlers, so the translation reads and compares the Email column as it is stored, passing the parameter through unchanged; no encryption or decryption is applied.",
    "Every table is written with the {{schema}} schema qualifier in the SQL text, as required; no ordering was added because the source HQL queries had no order by.",
    "The SELECT lists name the mapped columns explicitly instead of using *, which yields exactly the columns the Hibernate entities load and therefore the same values when compared column by column.",
    "In the entity classes the \"virtual\" modifiers of the NHibernate classes were dropped (plain POCO classes, no lazy loading needed) and the non-nullable string properties got a \"= null!;\" initializer so the file compiles without nullable-reference warnings; names and types are unchanged.",
    "ShopOrder and ShopOrderLine keep their Equals/GetHashCode overrides, which express the composite identifiers of the mapping.",
    "FindCustomerNames used to return IList<object[]> (a projection); it returns List<dynamic> with the columns CustomerId and Name, obtained from the non-generic Dapper Query overload so that no dynamic-specific type mapping is required.",
    "Dapper parameter placeholders are written @name and supplied as anonymous objects (new { since }, new { companyId, orderId }, new { email }, new { minPrice }, new { maxPrice }); the parameter names match the source HQL parameters.",
    "One file per query was produced, each with a public static class named after its method plus the suffix \"Query\" (e.g. FindOrdersSinceQuery), because a C# member may not carry the same name as its enclosing type; the method names are exactly those of the source methods.",
    "The tenant filter (filter-def \"tenant\", condition CompanyId = :companyId) is a Hibernate filter that is only active when enabled on the session; no source query enables it, so no CompanyId predicate was added to the queries that do not take one."
  ]
}
```