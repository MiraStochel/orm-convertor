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
public static List<ShopProduct> FindProductsMatching(IDbConnection connection, string pattern)
{
    return connection.Query<ShopProduct>(
        """
        SELECT *
        FROM {{schema}}.ShopProducts AS p
        WHERE p.ProductName LIKE @pattern
        """, new { pattern }).ToList();
}
}
```

FILE: SqlQuery.sql | SqlQuery
```sql
SELECT *
FROM {{schema}}.ShopProducts AS p
WHERE p.ProductName LIKE @pattern
```

REPORT:
```json
{
  "model": "tool 2.5.1",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "database catalog: Unused"
  ],
  "assumptions": [
    "Loss (ShopCustomer): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopCustomer): The source states SchemaName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopCustomer.CustomerId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopCustomer.Name): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopCustomer.Notes): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopCustomer): The source states PrimaryKey and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopCustomer.CustomerId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrder): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrder): The source states SchemaName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrder.CompanyId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrder.OrderId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrder.CustomerId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrder.PlacedAt): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrder.IsCancelled): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrder): The source states PrimaryKey and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrder.CompanyId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrder.OrderId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrderLine): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrderLine): The source states SchemaName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrderLine.CompanyId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrderLine.OrderId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrderLine.LineNumber): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrderLine.ProductId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrderLine.Description): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrderLine.Quantity): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrderLine.UnitPrice): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrderLine): The source states PrimaryKey and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrderLine.CompanyId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrderLine.OrderId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrderLine.LineNumber): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrderLineAllocation): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrderLineAllocation): The source states SchemaName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrderLineAllocation.CompanyId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrderLineAllocation.OrderId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrderLineAllocation.LineNumber): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrderLineAllocation.AllocationId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrderLineAllocation.AllocatedQuantity): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrderLineAllocation.Notes): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrderLineAllocation): The source states PrimaryKey and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrderLineAllocation.CompanyId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrderLineAllocation.OrderId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrderLineAllocation.LineNumber): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrderLineAllocation.AllocationId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopProduct): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopProduct): The source states SchemaName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopProduct.ProductId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopProduct.ProductName): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopProduct.Sku): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopProduct.UnitPrice): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopProduct.IsDiscontinued): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopProduct): The source states PrimaryKey and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopProduct.ProductId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Failure (query FindMostExpensiveLinePerProduct, unit FindMostExpensiveLinePerProduct.query.cs, artifact CSharpQuery): The projection 'g.OrderByDescending(ol => ol.UnitPrice).ThenBy(ol => ol.CompanyId).ThenBy(ol => ol.OrderId).First()' of a group is not a shape the query representation carries, and a grouped query has no whole entity to hand over in its place - the whole row beside a grouping is SQL no server reads; no artifact was generated.",
    "Loss (query FindProductsMatching, unit FindProductsMatching.query.cs, artifact CSharpQuery): The query reads 'pattern', a local the member computes before the query as '\"%\" + text.Trim() + \"%\"'; the generated method takes it as a parameter, so its caller computes the value.",
    "Loss (query FindProductsMatching, unit FindProductsMatching.query.cs, artifact CSharpQuery): The member runs 'if (string.IsNullOrWhiteSpace(text) || text.Length < 3) return new List<ShopP...' before the query, which may return or throw without running it; the generated method holds the query alone, so its caller keeps that condition."
  ]
}
```
