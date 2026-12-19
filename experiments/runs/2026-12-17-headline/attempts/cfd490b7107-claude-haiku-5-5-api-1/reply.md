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

FILE: FindBestRowPerGroup.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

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
    "The MyBatis resultMap elements in ShopMapper.xml are not queries; they are translated only as the entity classes (ShopCustomer, ShopOrder, ShopOrderLine, ShopOrderLineAllocation, ShopProduct, ShopDepartment, ShopProductLink), with Dapper matching columns to properties by name. Dapper needs no table annotations, so the schema appears only in the SQL text.",
    "Only one query exists (findBestRowPerGroup); it is translated as FindBestRowPerGroup, which takes only the IDbConnection, as the task specifies.",
    "The source resultType ShopOrderLine is replaced by a dynamic projection returning ProductId, LineNumber and Quantity, as the task specifies; the method returns List<dynamic>.",
    "The query has no parameters, so the call passes no parameter object to Dapper.",
    "The {{schema}} placeholder is written as [{{schema}}].[ShopOrderLines] in the SQL text, with bracket quoting; the source wrote it unbracketed as {{schema}}.ShopOrderLines.",
    "The SQL text is kept as written in the source, including the CTE, ROW_NUMBER ordering and the RowNumber = 1 filter, so the same rows are returned.",
    "Java Integer and int map to C# int for the non-null columns; nullable columns Notes (ShopCustomer, ShopOrderLineAllocation) and ParentDepartmentId (ShopDepartment) map to nullable C# types (string?, int?).",
    "Java LocalDateTime maps to DateTime for DATETIME2(3); boolean maps to bool for BIT; BigDecimal maps to decimal for DECIMAL(18,4).",
    "Non-nullable string properties are initialised to string.Empty to avoid nullable warnings; the entity files need no using directives because System is supplied implicitly.",
    "The query class is named FindBestRowPerGroupQuery to keep it distinct from the source mapper name; the file name is FindBestRowPerGroup.cs.",
    "No Java class is treated as a repository; no connection, configuration or table annotation is produced."
  ]
}
```