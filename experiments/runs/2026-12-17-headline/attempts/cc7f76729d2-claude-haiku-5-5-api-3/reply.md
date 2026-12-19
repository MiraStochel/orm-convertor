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

FILE: FindJoinOverTwoColumns.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindJoinOverTwoColumnsQuery
{
    public static List<dynamic> FindJoinOverTwoColumns(IDbConnection connection)
    {
        const string sql = """
            SELECT ol.Description AS Text, o.CustomerId AS CustomerId
            FROM {{schema}}.ShopOrderLines AS ol
            INNER JOIN {{schema}}.ShopOrders AS o ON o.CompanyId = ol.CompanyId AND o.OrderId = ol.OrderId
            WHERE o.CustomerId > 0
            """;

        return connection.Query(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact version not stated by my interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Dapper 2.1.79 core has no table or column mapping attributes, so the entity classes carry no annotations; Dapper matches result columns to properties by name, case-insensitively.",
    "Entity property types follow the database columns, not the Java types: NOT NULL columns are non-nullable (int, string, decimal, bool, DateTime) and NULL columns are nullable (int?, string?). Java Integer, int, BigDecimal, boolean and LocalDateTime map to int, decimal, bool and DateTime accordingly.",
    "Non-nullable string properties are initialised to string.Empty to avoid nullable-reference warnings.",
    "The MyBatis resultMaps in ShopMapper.xml have no direct Dapper equivalent and are not translated into code; their id and property names are reflected in the entity classes, and their composite keys are not enforced by Dapper.",
    "ShopMapper.xml contains no statements, so no query file is produced for it.",
    "The one statement in FindJoinOverTwoColumnsMapper.xml is translated as a projection returning List<dynamic> with the columns Text and CustomerId, as the caller's specification requires. The MyBatis resultType ShopOrderLine would not carry CustomerId as a property; this difference is resolved in favour of the specified projection.",
    "The SQL is kept as T-SQL inside a raw string literal, with the {{schema}} placeholder written for each table name; the query has no parameters, so Query is called without a parameter object.",
    "The query class is named FindJoinOverTwoColumnsQuery, in file FindJoinOverTwoColumns.cs, holding the method FindJoinOverTwoColumns(IDbConnection connection).",
    "The implicit usings System, System.Collections.Generic and System.Linq are not repeated in the files; the query file adds only System.Data and Dapper.",
    "The method does not open or dispose the connection; the caller owns it. The result is buffered, so the list is fully materialised before return.",
    "The Sku column (VARCHAR(32)) is mapped to string, DECIMAL(18,4) to decimal and DATETIME2(3) to DateTime."
  ]
}
```