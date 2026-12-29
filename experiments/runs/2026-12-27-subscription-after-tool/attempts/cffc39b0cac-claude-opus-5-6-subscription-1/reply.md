FILE: ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }

    public string Name { get; set; }

    public string? Notes { get; set; }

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

    public string Description { get; set; }

    public int Quantity { get; set; }

    public decimal UnitPrice { get; set; }

}
```

FILE: ShopOrderLineAllocation.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopOrderLineAllocation
{
    public int CompanyId { get; set; }

    public int OrderId { get; set; }

    public int LineNumber { get; set; }

    public int AllocationId { get; set; }

    public int AllocatedQuantity { get; set; }

    public string? Notes { get; set; }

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

FILE: FindMostExpensiveLinePerProductQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Shop;

public static class FindMostExpensiveLinePerProductQuery
{
    public static List<ShopOrderLine> FindMostExpensiveLinePerProduct(IDbConnection connection)
    {
        return connection.Query<ShopOrderLine>(
            """
            SELECT r.CompanyId, r.OrderId, r.LineNumber, r.ProductId, r.Description, r.Quantity, r.UnitPrice
            FROM (
                SELECT ol.CompanyId, ol.OrderId, ol.LineNumber, ol.ProductId, ol.Description, ol.Quantity, ol.UnitPrice,
                    ROW_NUMBER() OVER (
                        PARTITION BY ol.ProductId
                        ORDER BY ol.UnitPrice DESC, ol.CompanyId, ol.OrderId) AS RowNum
                FROM {{schema}}.ShopOrderLines AS ol
            ) AS r
            WHERE r.RowNum = 1
            """).ToList();
    }
}
```

FILE: FindProductsMatchingQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Shop;

public static class FindProductsMatchingQuery
{
    public static List<ShopProduct> FindProductsMatching(IDbConnection connection, string text)
    {
        if (string.IsNullOrWhiteSpace(text) || text.Length < 3)
            return new List<ShopProduct>();
        var pattern = "%" + text.Trim() + "%";
        return connection.Query<ShopProduct>(
            """
            SELECT *
            FROM {{schema}}.ShopProducts AS p
            WHERE p.ProductName LIKE @pattern
            """, new { pattern }).ToList();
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
    "The interface supplied a system prompt with agent instructions and environment details (working directory, platform, shell, date, model name); not used for the translation.",
    "The interface supplied the user's email address as account context; not used for the translation."
  ],
  "assumptions": [
    "FindMostExpensiveLinePerProduct: written with ROW_NUMBER() partitioned by ProductId and ordered by UnitPrice DESC, CompanyId, OrderId, keeping the first row of each partition; this is the equivalent of First() on each ordered group.",
    "FindMostExpensiveLinePerProduct: the source ordering does not include LineNumber, so where one order holds several lines of the same product at the same highest unit price, the input does not determine which line is returned. The ordering is kept exactly as in the source and no tie-breaker was added.",
    "FindMostExpensiveLinePerProduct, FindProductsMatching: the source gives no order to the returned rows, so the SQL has no outer ORDER BY and the rows are assumed to be compared without regard to order.",
    "FindProductsMatching: corrected to take the source parameter 'text' instead of 'pattern'; the guard (null, whitespace or fewer than 3 characters before trimming returns an empty list) and the computation of the pattern from the trimmed text are now inside the method, as in the source.",
    "FindProductsMatching: wildcard characters (%, _, [) inside 'text' are not escaped, because the source does not escape them.",
    "The file SqlQuery.sql of the program's translation was left out: its role SqlQuery is not among the roles the task allows, and its SQL text is contained in FindProductsMatchingQuery.cs.",
    "Table names, schema, primary keys and key generation have no counterpart in plain Dapper entity classes; the table and schema names appear in the SQL texts and the rest is dropped.",
    "The entity classes are unchanged; their non-nullable string properties without an initializer are assumed to cause only nullable warnings, which the caller does not treat as errors."
  ]
}
```