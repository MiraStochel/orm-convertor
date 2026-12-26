FILE: ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

// Rows of [{{schema}}].[ShopCustomers]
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

// Rows of [{{schema}}].[ShopOrders]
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

// Rows of [{{schema}}].[ShopOrderLines]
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

// Rows of [{{schema}}].[ShopOrderLineAllocations]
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

// Rows of [{{schema}}].[ShopProducts]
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

// Rows of [{{schema}}].[ShopDepartments]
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

// Rows of [{{schema}}].[ShopProductLinks]
public class ShopProductLink
{
    public int LinkId { get; set; }
    public int FromProductId { get; set; }
    public int ToProductId { get; set; }
}
```

FILE: FindResultMapper.query.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindResultMapper
{
    private const string Sql = """
        WITH LineCount AS (
            SELECT ol.CompanyId AS CompanyId, ol.OrderId AS OrderId, COUNT(*) AS Lines
            FROM [{{schema}}].[ShopOrderLines] AS ol
            WHERE ol.ProductId IN @ids
            GROUP BY ol.CompanyId, ol.OrderId)
        SELECT o.CompanyId AS CompanyId, o.OrderId AS OrderId, lc.Lines AS Lines
        FROM [{{schema}}].[ShopOrders] AS o
        JOIN LineCount AS lc ON lc.CompanyId = o.CompanyId AND lc.OrderId = o.OrderId
        """;

    public static List<dynamic> FindResult(IDbConnection connection, IEnumerable<int> ids)
    {
        return connection.Query<dynamic>(Sql, new { ids }).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Fable 5.2 (model ID claude-fable-5-2), running as a Claude agent built on Anthropic's Claude Agent SDK",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface attached a system reminder containing the user's e-mail address; it was ignored and is not reproduced here.",
    "The interface supplied an environment description (working directory, platform, shell, OS version, current date, model name); only the model name was used, to fill the 'model' field of this report."
  ],
  "assumptions": [
    "ShopMapper.xml holds only result maps that map each column to the property of the same name. Dapper maps columns to properties by name, so the seven entity classes carry that mapping and no separate file is emitted for it.",
    "FindResultMapper.query.java and FindResultMapper.xml together form one query and are translated into the single file FindResultMapper.query.cs, with the static class FindResultMapper and the method FindResult.",
    "The method name is FindResult in PascalCase, as the caller names it, instead of the Java spelling findResult.",
    "The source declares resultType ShopOrder, which has no Lines property. Because the caller reads CompanyId, OrderId and Lines, the query returns List<dynamic> with exactly these three columns.",
    "The MyBatis <foreach> over ids is translated into Dapper's list expansion (IN @ids), which sends one integer parameter per element, as the source does.",
    "For an empty ids list the source would produce 'IN ()' and fail with a syntax error; the Dapper translation returns no rows instead. The caller is assumed to pass a non-empty list of fewer than about 2100 elements, the SQL Server parameter limit that applies to both versions.",
    "The ids parameter is declared as IEnumerable<int>, so that a List<int>, an int[] or any other sequence of integers can be passed.",
    "Java Integer fields over NOT NULL columns are typed int; ParentDepartmentId, over a nullable column, is int?. String properties over NOT NULL columns are non-nullable and initialised to string.Empty; the Notes properties are string?. BigDecimal becomes decimal, LocalDateTime becomes DateTime, and boolean becomes bool.",
    "The private Java fields become public properties with a getter and a setter under the same names.",
    "Table names are written as [{{schema}}].[Table] with brackets, as in the DDL; the input writes {{schema}}.Table without brackets, and both name the same objects.",
    "Dapper has no table-mapping attribute in the core package, so the entity classes carry no attribute; the table each one maps is named in a comment.",
    "No command timeout, transaction or Dapper setting is configured; the method uses the connection as it is given."
  ]
}
```