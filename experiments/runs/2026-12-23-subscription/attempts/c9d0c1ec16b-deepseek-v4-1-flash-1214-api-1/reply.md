FILE: Shop.cs | CSharpEntity
```csharp
using System;

namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; }
    public string? Notes { get; set; }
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
    public string Description { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}

public class ShopOrderLineAllocation
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int LineNumber { get; set; }
    public int AllocationId { get; set; }
    public int AllocatedQuantity { get; set; }
    public string? Notes { get; set; }
}

public class ShopProduct
{
    public int ProductId { get; set; }
    public string ProductName { get; set; }
    public string Sku { get; set; }
    public decimal UnitPrice { get; set; }
    public bool IsDiscontinued { get; set; }
}
```

FILE: FindMostExpensiveLinePerProduct.query.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindMostExpensiveLinePerProductQuery
{
    public static List<ShopOrderLine> FindMostExpensiveLinePerProduct(IDbConnection connection)
    {
        const string sql = @"
            WITH RankedLines AS
            (
                SELECT
                    ol.CompanyId,
                    ol.OrderId,
                    ol.LineNumber,
                    ol.ProductId,
                    ol.Description,
                    ol.Quantity,
                    ol.UnitPrice,
                    ROW_NUMBER() OVER (
                        PARTITION BY ol.ProductId
                        ORDER BY ol.UnitPrice DESC, ol.CompanyId ASC, ol.OrderId ASC
                    ) AS RowNumber
                FROM {{schema}}.ShopOrderLines AS ol
            )
            SELECT
                CompanyId,
                OrderId,
                LineNumber,
                ProductId,
                Description,
                Quantity,
                UnitPrice
            FROM RankedLines
            WHERE RowNumber = 1";

        return connection.Query<ShopOrderLine>(sql).ToList();
    }
}
```

FILE: FindProductsMatching.query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindProductsMatchingQuery
{
    public static List<ShopProduct> FindProductsMatching(IDbConnection connection, string text)
    {
        if (string.IsNullOrWhiteSpace(text) || text.Length < 3)
            return new List<ShopProduct>();

        var pattern = "%" + text.Trim() + "%";

        const string sql = @"
            SELECT
                p.ProductId,
                p.ProductName,
                p.Sku,
                p.UnitPrice,
                p.IsDiscontinued
            FROM {{schema}}.ShopProducts AS p
            WHERE p.ProductName LIKE @pattern";

        return connection.Query<ShopProduct>(sql, new { pattern }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "OpenAI GPT-5 (exact version not exposed)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The query source fragments have no enclosing class or namespace; they were placed in namespace Shop, and the static classes were named FindMostExpensiveLinePerProductQuery and FindProductsMatchingQuery while preserving the method names.",
    "The input file names, including the .query.cs suffix, were preserved.",
    "The first source method is declared void but materializes its query with ToList(); following the instruction that both queries return entity rows, the translated method returns List<ShopOrderLine>.",
    "The EF Core GroupBy/OrderBy/First query was translated with ROW_NUMBER partitioned by ProductId and ordered by UnitPrice descending, CompanyId ascending, then OrderId ascending; ties remain subject to SQL Server's choice as in the source ordering.",
    "EF.Functions.Like was translated to T-SQL LIKE with the same pattern parameter and no additional wildcard escaping.",
    "The source guard using string.IsNullOrWhiteSpace(text) and text.Length < 3 is retained in C# before executing the SQL."
  ]
}
```