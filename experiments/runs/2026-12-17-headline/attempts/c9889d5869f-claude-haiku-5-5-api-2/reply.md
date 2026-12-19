FILE: ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopCustomer
{
    public int? CustomerId { get; set; }
    public string? Name { get; set; }
    public string? Notes { get; set; }
}
```

FILE: ShopOrder.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopOrder
{
    public int? CompanyId { get; set; }
    public int? OrderId { get; set; }
    public int? CustomerId { get; set; }
    public DateTime? PlacedAt { get; set; }
    public bool IsCancelled { get; set; }
}
```

FILE: ShopOrderLine.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopOrderLine
{
    public int? CompanyId { get; set; }
    public int? OrderId { get; set; }
    public int? LineNumber { get; set; }
    public int? ProductId { get; set; }
    public string? Description { get; set; }
    public int Quantity { get; set; }
    public decimal? UnitPrice { get; set; }
}
```

FILE: ShopOrderLineAllocation.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopOrderLineAllocation
{
    public int? CompanyId { get; set; }
    public int? OrderId { get; set; }
    public int? LineNumber { get; set; }
    public int? AllocationId { get; set; }
    public int AllocatedQuantity { get; set; }
    public string? Notes { get; set; }
}
```

FILE: ShopProduct.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopProduct
{
    public int? ProductId { get; set; }
    public string? ProductName { get; set; }
    public string? Sku { get; set; }
    public decimal? UnitPrice { get; set; }
    public bool IsDiscontinued { get; set; }
}
```

FILE: ShopDepartment.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopDepartment
{
    public int? DepartmentId { get; set; }
    public int? ParentDepartmentId { get; set; }
    public string? Name { get; set; }
}
```

FILE: ShopProductLink.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopProductLink
{
    public int? LinkId { get; set; }
    public int? FromProductId { get; set; }
    public int? ToProductId { get; set; }
}
```

FILE: FindRecursiveDescentOfAHierarchyMapper.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindRecursiveDescentOfAHierarchyMapper
{
    public static List<dynamic> FindRecursiveDescentOfAHierarchy(IDbConnection connection)
    {
        const string sql = """
            WITH DepartmentTree AS (
                SELECT d.DepartmentId AS DepartmentId, d.Name AS Name, 0 AS Depth
                FROM {{schema}}.ShopDepartments AS d
                WHERE d.ParentDepartmentId IS NULL
                UNION ALL
                SELECT c.DepartmentId, c.Name, t.Depth + 1
                FROM {{schema}}.ShopDepartments AS c
                JOIN DepartmentTree AS t ON c.ParentDepartmentId = t.DepartmentId)
            SELECT t.DepartmentId AS DepartmentId, t.Name AS Name, t.Depth AS Depth
            FROM DepartmentTree AS t
            WHERE t.Depth >= 2
            """;

        return connection.Query<dynamic>(sql).ToList();
    }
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
    "ShopMapper.xml contains only resultMap definitions and no queries, so it produces no query file. Its maps are carried by the entity classes, since Dapper maps columns to properties by name.",
    "The Java classes ShopCustomer, ShopOrder, ShopOrderLine, ShopOrderLineAllocation, ShopProduct, ShopDepartment and ShopProductLink were each translated to one entity file with the same name, in namespace Shop.",
    "Java Integer maps to int?, String to string?, BigDecimal to decimal?, LocalDateTime to DateTime?. Java primitive int maps to int and boolean to bool, so Quantity and AllocatedQuantity are int and IsCancelled and IsDiscontinued are bool.",
    "The query FindRecursiveDescentOfAHierarchy is translated as the source defines it, with the table ShopDepartments written as {{schema}}.ShopDepartments in both table references. The spec's projection rule applies: it returns List<dynamic> with the columns DepartmentId, Name and Depth.",
    "The query takes no parameters, so Dapper is called with the SQL text only.",
    "The SQL is kept as the T-SQL of SQL Server 2022 with the XML entity &gt;= restored to >=. The recursive CTE is unchanged, including the absence of any cycle guard, so the source's behaviour on cyclic data is preserved.",
    "The SQL is held in a C# 14 raw string literal. The placeholder {{schema}} is plain text inside it and is replaced before compilation.",
    "The query class is named FindRecursiveDescentOfAHierarchyMapper, matching the source mapper name, and its file is named FindRecursiveDescentOfAHierarchyMapper.cs.",
    "The entity files need no using directives because they use only the keywords DateTime and decimal, which the implicit System using covers.",
    "ShopProductLink, ShopProduct and the other entity classes are not read by any query here, so their files exist only to carry the input's classes."
  ]
}
```