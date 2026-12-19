FILE: ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Notes { get; set; }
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
    public string Description { get; set; } = string.Empty;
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
    public string ProductName { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public bool IsDiscontinued { get; set; }
}
```

FILE: ShopDepartment.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopDepartment
{
    public int DepartmentId { get; set; }
    public int? ParentDepartmentId { get; set; }
    public string Name { get; set; } = string.Empty;
}
```

FILE: ShopProductLink.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopProductLink
{
    public int LinkId { get; set; }
    public int FromProductId { get; set; }
    public int ToProductId { get; set; }
}
```

FILE: FindListAggregationOverACorrelatedSubqueryQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindListAggregationOverACorrelatedSubqueryQuery
{
    public static List<dynamic> FindListAggregationOverACorrelatedSubquery(IDbConnection connection)
    {
        const string sql = @"
SELECT p.ProductId AS ProductId, p.ProductName AS ProductName, (SELECT STRING_AGG(ol.Description, '; ') WITHIN GROUP (ORDER BY ol.LineNumber ASC) FROM {{schema}}.ShopOrderLines AS ol WHERE ol.ProductId = p.ProductId AND ol.Quantity > 2) AS Descriptions
FROM {{schema}}.ShopProducts AS p
WHERE p.UnitPrice > 20";

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude, a model by Anthropic (exact version not stated in my context)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "ShopMapper.xml contains only resultMap definitions and no queries, so it yields no query file; Dapper maps result columns to entity properties by name (case-insensitively), which replaces the resultMap id/result declarations, and composite keys need no declaration in Dapper.",
    "Each Java class maps to one C# entity class with the same name and properties; the Java namespace 'Shop' becomes 'namespace Shop;'.",
    "Java Integer and int on NOT NULL columns map to int; nullable columns map to int? (ParentDepartmentId) or string? (Notes); String on NOT NULL columns maps to string initialized with string.Empty to avoid nullable warnings.",
    "Java LocalDateTime maps to DateTime (DATETIME2(3)), boolean to bool (BIT), BigDecimal to decimal (DECIMAL(18,4)).",
    "ShopOrder.cs carries 'using System;' for DateTime; the entity files are assumed to compile in the same assembly as the query files, so the implicit usings apply to them too.",
    "The source query's resultType is ShopProduct, but the Descriptions column is not a ShopProduct property and MyBatis would ignore it; following the specified contract, the translated query returns dynamic rows carrying ProductId, ProductName and Descriptions.",
    "The query class is named FindListAggregationOverACorrelatedSubqueryQuery because C# forbids a member having the name of its enclosing type; the method keeps the source query name FindListAggregationOverACorrelatedSubquery.",
    "The SQL text is kept as in the source, with the {{schema}} placeholder written in front of every table name and no parameters, so the method takes only the connection.",
    "The STRING_AGG aggregation, the correlated subquery and the filters (Quantity > 2, UnitPrice > 20) are kept unchanged; the row order is not compared, so no ORDER BY is added to the outer query."
  ]
}
```