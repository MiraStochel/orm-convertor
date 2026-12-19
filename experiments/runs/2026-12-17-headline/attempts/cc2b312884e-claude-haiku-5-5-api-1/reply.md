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

FILE: FindIntermediateResultReadTwice.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindIntermediateResultReadTwiceQuery
{
    private const string Sql = """
        WITH LineCount AS (
            SELECT ol.CompanyId AS CompanyId, ol.OrderId AS OrderId, COUNT(*) AS Lines
            FROM [{{schema}}].[ShopOrderLines] AS ol
            GROUP BY ol.CompanyId, ol.OrderId)
        SELECT o.CompanyId AS CompanyId, o.OrderId AS OrderId, lc.Lines AS Lines
        FROM [{{schema}}].[ShopOrders] AS o
        JOIN LineCount AS lc ON lc.CompanyId = o.CompanyId AND lc.OrderId = o.OrderId
        WHERE lc.Lines >= (SELECT MAX(m.Lines) FROM LineCount AS m)
        """;

    public static List<dynamic> FindIntermediateResultReadTwice(IDbConnection connection)
    {
        return connection.Query(Sql).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude, made by Anthropic (exact version not stated in my context)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Each Java entity class becomes one plain C# class in namespace Shop, with the Java field names kept as property names and types taken from the database columns: INT NOT NULL to int, INT NULL to int?, NVARCHAR NOT NULL to string, NVARCHAR NULL to string?, DATETIME2(3) to DateTime, BIT to bool, DECIMAL(18,4) to decimal.",
    "The entity classes carry no table or column attributes; Dapper maps by column name, and the schema appears only in the SQL text.",
    "ShopMapper.xml contains only resultMap definitions and no queries, so it gets no query file; its result maps are represented by the entity classes and by Dapper's default name mapping.",
    "FindIntermediateResultReadTwiceMapper.xml yields one query file, FindIntermediateResultReadTwice.cs, with the static class FindIntermediateResultReadTwiceQuery and the method FindIntermediateResultReadTwice(IDbConnection connection).",
    "The method returns List<dynamic> with the columns CompanyId, OrderId and Lines, as the task specifies. The MyBatis resultType ShopOrder would have dropped Lines, because ShopOrder has no such property; this translation deliberately does not follow that behaviour.",
    "The SQL text is the source query unchanged except for two things: table names are written as [{{schema}}].[Table] with brackets, and the XML escape &gt;= is written as >=. No ORDER BY is added, so row order is not defined, which matches the stated comparison rule.",
    "The query has no parameters, so it is run as connection.Query(Sql) with no parameter object, and the result is buffered by Dapper's default.",
    "The SQL is held in a C# raw string literal so that the T-SQL needs no escaping."
  ]
}
```