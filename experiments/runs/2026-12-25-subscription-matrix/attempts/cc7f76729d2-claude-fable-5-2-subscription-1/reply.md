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

FILE: FindResultMapper.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindResultMapper
{
    public static List<dynamic> FindResult(IDbConnection connection)
    {
        const string sql = @"SELECT ol.Description AS [Text], o.CustomerId AS [CustomerId]
FROM [{{schema}}].[ShopOrderLines] AS ol
INNER JOIN [{{schema}}].[ShopOrders] AS o ON o.CompanyId = ol.CompanyId AND o.OrderId = ol.OrderId
WHERE o.CustomerId > 0";

        return connection.Query(sql).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Fable 5.2 (claude-fable-5-2), running as a Claude agent built on Anthropic's Claude Agent SDK",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface automatically attached the user's e-mail address as account context; it was ignored and is not used anywhere in the translation.",
    "The interface's system prompt supplied an environment description (working directory, platform, shell, OS version, current date, model name); it was ignored except for naming the model in this report."
  ],
  "assumptions": [
    "The query method is named FindResult (PascalCase of the select id findResult, as the caller names it) and lives in the static class FindResultMapper, named after the source mapper namespace; a class named FindResult could not contain a method of the same name in C#.",
    "The source select declares resultType ShopOrderLine, but its columns Text and CustomerId match no property of that class, so under MyBatis default settings each row would map to null. Following the caller's description, the translation returns the projection as List<dynamic> with the columns Text and CustomerId, one row per row of the SQL result.",
    "ShopMapper.xml contains only result maps and no query. Dapper maps columns to properties by name and the column names equal the property names, so the result maps are fully expressed by the entity classes and no separate file is emitted for ShopMapper.xml.",
    "Entity properties are typed after the table columns: NOT NULL INT columns become int (although the Java fields are Integer), nullable columns become int? or string?, DATETIME2(3) becomes DateTime, DECIMAL(18,4) becomes decimal, BIT becomes bool.",
    "Non-nullable string properties are initialised with string.Empty to avoid nullable-reference warnings; Dapper overwrites them when it materialises a row.",
    "The schema placeholder is written as [{{schema}}] in a non-interpolated verbatim string, as the DDL writes it, assuming it is replaced with a bare schema name before compilation.",
    "The method sets no command timeout and opens no transaction, since the caller supplies that environment.",
    "The source query has no ORDER BY, so the translation adds none; row order is not compared."
  ]
}
```