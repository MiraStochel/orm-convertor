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

FILE: FindResultMapper.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindResultMapper
{
    public static List<ShopProduct> FindResult(IDbConnection connection)
    {
        const string sql = """
            SELECT p.ProductId, p.ProductName, p.Sku, p.UnitPrice, p.IsDiscontinued
            FROM [{{schema}}].[ShopProducts] AS p
            WHERE p.ProductName LIKE 'W%'
            """;

        return connection.Query<ShopProduct>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, made by Anthropic (exact version not certain)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "ShopMapper.xml contains only resultMap definitions and no statements, so it yields no query file; its resultMaps are not translated because Dapper maps result columns to entity properties by name (case-insensitive, DefaultTypeMap.MatchNamesWithUnderscores is false). Its id/result distinctions have no Dapper counterpart and are dropped.",
    "Entity classes are named after the Java classes (ShopCustomer, ShopOrder, ShopOrderLine, ShopOrderLineAllocation, ShopProduct, ShopDepartment, ShopProductLink) and have one property per Java field with the same name, in the same order.",
    "Java Integer fields on NOT NULL columns map to int; Java Integer ParentDepartmentId on a NULL column maps to int?; Notes columns that are NULL map to string?; NOT NULL string columns map to string initialised to string.Empty so that nullable-reference analysis is satisfied.",
    "Java int/boolean fields map to int/bool; LocalDateTime maps to DateTime (DATETIME2(3) read as DateTime); BigDecimal maps to decimal (DECIMAL(18,4)).",
    "Entity classes carry no table attribute: Dapper has no built-in table mapping and Dapper.Contrib is not permitted, so the schema {{schema}} appears only in the SQL text of the query.",
    "The findResult query has no parameters, so its method takes only the IDbConnection, as the caller specifies; the query is called with Query<ShopProduct>(sql) without an anonymous parameter object.",
    "SELECT * is replaced by an explicit list of the five ShopProducts columns in the order the caller reads them; the table reference is written as [{{schema}}].[ShopProducts] and the predicate LIKE 'W%' is kept unchanged.",
    "The query class is named FindResultMapper after the source mapper namespace, in file FindResultMapper.cs; its method is FindResult, returning List<ShopProduct> because the source resultType is ShopProduct.",
    "Result ordering is not specified by the source, so no ORDER BY is added; the caller does not compare order.",
    "No connection is opened, no transaction begun and no command timeout set; these are left to the caller as specified."
  ]
}
```