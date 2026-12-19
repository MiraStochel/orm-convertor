FILE: ShopCustomer.cs | CSharpEntity
```csharp
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopCustomers", Schema = "{{schema}}")]
public class ShopCustomer
{
    [Key]
    public int CustomerId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Notes { get; set; }
}
```

FILE: ShopOrder.cs | CSharpEntity
```csharp
using System;
using System.ComponentModel.DataAnnotations;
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
}
```

FILE: ShopOrderLine.cs | CSharpEntity
```csharp
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopOrderLines", Schema = "{{schema}}")]
public class ShopOrderLine
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int LineNumber { get; set; }
    public int ProductId { get; set; }
    public string Description { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}
```

FILE: ShopOrderLineAllocation.cs | CSharpEntity
```csharp
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopOrderLineAllocations", Schema = "{{schema}}")]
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
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopProducts", Schema = "{{schema}}")]
public class ShopProduct
{
    [Key]
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public bool IsDiscontinued { get; set; }
}
```

FILE: FindMostExpensiveLinePerProduct.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindMostExpensiveLinePerProductQuery
{
    public static List<ShopOrderLine> FindMostExpensiveLinePerProduct(IDbConnection connection)
    {
        const string sql = """
            WITH ranked AS (
                SELECT ol.CompanyId, ol.OrderId, ol.LineNumber, ol.ProductId, ol.Description, ol.Quantity, ol.UnitPrice,
                       ROW_NUMBER() OVER (PARTITION BY ol.ProductId
                                          ORDER BY ol.UnitPrice DESC, ol.CompanyId ASC, ol.OrderId ASC, ol.LineNumber ASC) AS rn
                FROM [{{schema}}].[ShopOrderLines] AS ol
            )
            SELECT r.CompanyId, r.OrderId, r.LineNumber, r.ProductId, r.Description, r.Quantity, r.UnitPrice
            FROM ranked AS r
            WHERE r.rn = 1
            ORDER BY r.ProductId
            """;
        return connection.Query<ShopOrderLine>(sql).ToList();
    }
}
```

FILE: FindProductsMatching.cs | CSharpQuery
```csharp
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
        const string sql = """
            SELECT p.ProductId, p.ProductName, p.Sku, p.UnitPrice, p.IsDiscontinued
            FROM [{{schema}}].[ShopProducts] AS p
            WHERE p.ProductName LIKE @pattern
            ORDER BY p.ProductId
            """;
        return connection.Query<ShopProduct>(sql, new { pattern }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, a large language model by Anthropic (exact version not stated by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Column names equal the property names of the entity classes (EF default, no column-mapping attributes in the input), so Dapper maps them by name.",
    "The schema placeholder is written in square brackets in SQL text and in the Table attribute as {{schema}}.",
    "Entity classes keep the Table attribute and the Key attribute of the input; the EF-only PrimaryKey attribute is omitted because EF Core is not referenced, and composite keys carry no attribute.",
    "Non-nullable string properties are initialised to string.Empty to avoid nullable warnings; a NULL in the database is still assigned as null by Dapper, as it would be by EF.",
    "FindMostExpensiveLinePerProduct: the source returns no value and keeps its result in a local variable; the translation returns the list of ShopOrderLine rows, one per ProductId.",
    "FindMostExpensiveLinePerProduct: the source's ordering (UnitPrice descending, then CompanyId, then OrderId) leaves ties unresolved when a product has equal-priced lines in one order; LineNumber was added as a final tie-break so the result is deterministic. The source's own result would be arbitrary in that case.",
    "FindMostExpensiveLinePerProduct: the GroupBy/First logic is expressed as ROW_NUMBER() OVER (PARTITION BY ProductId ...) WHERE rn = 1, which yields the same rows as the EF translation.",
    "ORDER BY ProductId was added to both queries for deterministic output; the source specifies no order, so the comparison is assumed to be order-insensitive or to use this order.",
    "FindProductsMatching: the guard checks the untrimmed text length and the pattern is built from the trimmed text, as in the source; the pattern is not escaped for % or _, matching EF Core's EF.Functions.Like translation without an ESCAPE clause.",
    "The query classes are named FindMostExpensiveLinePerProductQuery and FindProductsMatchingQuery because a member cannot have the same name as its enclosing class; the public static methods keep the source names.",
    "Dapper parameter @pattern is supplied from an anonymous object with a member named pattern; the SQL Server collation and LIKE semantics are the same for both sides because both run on the same server.",
    "The implicit usings System, System.Collections.Generic and System.Linq supply List<T>, ToList() and DateTime, so the query files add only System.Data and Dapper."
  ]
}
```