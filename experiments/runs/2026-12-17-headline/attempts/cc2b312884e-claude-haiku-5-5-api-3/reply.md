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

FILE: FindIntermediateResultReadTwiceMapper.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindIntermediateResultReadTwiceMapper
{
    public static List<dynamic> FindIntermediateResultReadTwice(IDbConnection connection)
    {
        const string sql = """
            WITH LineCount AS (
                SELECT ol.CompanyId AS CompanyId, ol.OrderId AS OrderId, COUNT(*) AS Lines
                FROM [{{schema}}].[ShopOrderLines] AS ol
                GROUP BY ol.CompanyId, ol.OrderId)
            SELECT o.CompanyId AS CompanyId, o.OrderId AS OrderId, lc.Lines AS Lines
            FROM [{{schema}}].[ShopOrders] AS o
            JOIN LineCount AS lc ON lc.CompanyId = o.CompanyId AND lc.OrderId = o.OrderId
            WHERE lc.Lines >= (SELECT MAX(m.Lines) FROM LineCount AS m)
            """;

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude, by Anthropic (exact version not stated by my interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Each Java entity class becomes one C# entity file in namespace Shop; the Java package Shop is kept as the namespace.",
    "Java Integer and int map to C# int, and the Java type of each property is kept as the column type of the database; nullability follows the database: Notes (ShopCustomers, ShopOrderLineAllocations) and ParentDepartmentId (ShopDepartments) are nullable and map to string? and int?; all other columns are NOT NULL and map to non-nullable types, with string properties initialised to string.Empty for nullable reference types.",
    "Java LocalDateTime maps to DateTime (DATETIME2(3)); BigDecimal maps to decimal (DECIMAL(18,4)); boolean maps to bool (BIT).",
    "Each entity class carries a System.ComponentModel.DataAnnotations.Schema TableAttribute naming its table in schema {{schema}}. This attribute is part of the .NET shared framework, so no package is needed. Dapper core does not read it, and the query uses explicit SQL text.",
    "ShopMapper.xml holds only resultMaps and no queries. Its mapping role is taken over by the entity classes and Dapper's name-based column mapping. No query file is produced for it, since it has no queries and no repository class is allowed.",
    "The only query, findIntermediateResultReadTwice, has no parameters, so its method takes only the connection, as the caller requires.",
    "The source declares resultType ShopOrder, but the source's own columns include Lines, which ShopOrder does not have. The task specifies a projection, so the translation returns List<dynamic> with columns CompanyId, OrderId and Lines, as Dapper's dynamic rows.",
    "The query class is named FindIntermediateResultReadTwiceMapper, after the source mapper and its namespace, and the method is named FindIntermediateResultReadTwice.",
    "The SQL is kept verbatim as T-SQL, with the XML entity &gt;= read back as >=, and each table is written as [{{schema}}].[Table] so that the placeholder is replaced inside the bracketed identifier.",
    "The SQL runs as a C# 11 raw string literal, so no escaping is needed. Dapper's Query<dynamic> returns the rows, and ToList() converts them to List<dynamic>.",
    "No tool, search, file access or external source was used in producing this answer."
  ]
}
```