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

FILE: FindResult.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindResultQuery
{
    public static List<dynamic> FindResult(IDbConnection connection)
    {
        const string sql = """
            SELECT lc.Lines AS Lines, COUNT(*) AS Orders
            FROM (SELECT ol.CompanyId AS CompanyId, ol.OrderId AS OrderId, COUNT(*) AS Lines
                  FROM {{schema}}.ShopOrderLines ol
                  GROUP BY ol.CompanyId, ol.OrderId) lc
            WHERE lc.CompanyId > 1
            GROUP BY lc.Lines
            """;

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude, a large language model by Anthropic (exact version not stated here)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Column SQL types are not given; Java Integer primary keys and non-nullable Integer columns are mapped to int, nullable Integer columns to int?, nullable String to string?, non-nullable String to string with an empty-string initializer, LocalDateTime to DateTime, BigDecimal to decimal, boolean and int to bool and int.",
    "Dapper maps by column name with default settings, so the entity classes carry no Table, Column or Id attributes; the table name and schema appear only in the SQL text, written as {{schema}}.ShopOrderLines.",
    "The nested IdClass key classes (ShopOrder.CustomerOrderId, ShopOrderLine.OrderLineId, ShopOrderLineAllocation.OrderLineAllocationId) are not translated into C# classes, because Dapper has no identity map and needs no composite key type; each input entity file is translated into one entity class.",
    "The Java identity generation (GenerationType.IDENTITY) has no counterpart in the translated code, which only reads rows.",
    "The JPQL query is translated to T-SQL keeping its structure: the inner derived table groups ShopOrderLines by CompanyId and OrderId, and the outer query filters CompanyId > 1 and groups by Lines.",
    "count(ol) on an entity alias is translated to COUNT(*); the entity row is never null, so both count the same rows.",
    "The query class is named FindResultQuery, because a member named FindResult inside a class named FindResult would clash with the class name; the method is named FindResult as required.",
    "FindResult has no parameters, so the method takes only the IDbConnection and calls Query<dynamic> without a parameter object; it returns List<dynamic> with the columns Lines and Orders as aliased in the SQL.",
    "The COUNT results are int in SQL Server, so Lines and Orders are returned as int values.",
    "The row order is not compared, so no ORDER BY clause is added.",
    "The Java nullable flag on the entity fields is taken to describe the column; primary key and non-nullable columns are non-null in the C# types."
  ]
}
```