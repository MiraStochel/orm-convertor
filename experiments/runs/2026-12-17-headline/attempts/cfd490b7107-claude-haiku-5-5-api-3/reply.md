FILE: ShopCustomer.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopCustomers", Schema = "{{schema}}")]
public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Notes { get; set; }
}
```

FILE: ShopOrder.cs | CSharpEntity
```csharp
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

FILE: ShopDepartment.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopDepartments", Schema = "{{schema}}")]
public class ShopDepartment
{
    public int DepartmentId { get; set; }
    public int? ParentDepartmentId { get; set; }
    public string Name { get; set; } = string.Empty;
}
```

FILE: ShopProductLink.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopProductLinks", Schema = "{{schema}}")]
public class ShopProductLink
{
    public int LinkId { get; set; }
    public int FromProductId { get; set; }
    public int ToProductId { get; set; }
}
```

FILE: FindBestRowPerGroup.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindBestRowPerGroupQuery
{
    private const string Sql = @"
WITH Ranked AS (
    SELECT ol.ProductId AS ProductId, ol.LineNumber AS LineNumber, ol.Quantity AS Quantity,
           ROW_NUMBER() OVER (PARTITION BY ol.ProductId ORDER BY ol.Quantity DESC, ol.LineNumber ASC) AS RowNumber
    FROM [{{schema}}].[ShopOrderLines] AS ol)
SELECT r.ProductId AS ProductId, r.LineNumber AS LineNumber, r.Quantity AS Quantity
FROM Ranked AS r
WHERE r.RowNumber = 1";

    public static List<dynamic> FindBestRowPerGroup(IDbConnection connection)
    {
        return connection.Query<dynamic>(Sql).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude, a large language model by Anthropic (exact version not stated in this conversation)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The schema placeholder {{schema}} is written in each table annotation (Table attribute Schema argument) and in the SQL text; the placeholder is replaced before compilation.",
    "Each Java entity class maps to the table of the same name in the database and is translated to a C# entity class with the same property names; NOT NULL columns map to non-nullable C# types and NULL columns to nullable ones (Notes, ParentDepartmentId).",
    "Java Integer and int map to C# int, BigDecimal to decimal, LocalDateTime to DateTime, boolean to bool, String to string.",
    "The Table attribute from System.ComponentModel.DataAnnotations.Schema is used only to record the table and schema; Dapper does not need it for queries.",
    "The MyBatis resultMap elements are not queries and are not translated into query files; Dapper maps columns by name, so no mapping code is needed for them.",
    "The only query is findBestRowPerGroup; it returns a projection, so the translation returns List<dynamic> with the columns ProductId, LineNumber and Quantity, as the caller requires, and takes no parameters.",
    "The MyBatis schema reference {{schema}}.ShopOrderLines is written as [{{schema}}].[ShopOrderLines] with brackets; this names the same table.",
    "LineNumber is unique only within a (CompanyId, OrderId) pair, so ties across orders are possible. Ties with equal Quantity and equal LineNumber produce identical projected rows, so the projected output is the same whichever row the window function picks.",
    "The MyBatis query text is kept as written, including the CTE and ROW_NUMBER logic; the row order is not compared, as the caller specified.",
    "String properties that are not nullable are initialized to string.Empty to avoid nullable warnings; Dapper overwrites them when it maps rows.",
    "The query class is named FindBestRowPerGroupQuery because a method cannot share the name of its enclosing class; the method keeps the name FindBestRowPerGroup."
  ]
}
```