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

public static class FindResultMapper
{
    public static List<dynamic> FindResult(IDbConnection connection)
    {
        const string sql = @"
SELECT p.ProductId AS ProductId, p.ProductName AS ProductName, (SELECT STRING_AGG(ol.Description, '; ') WITHIN GROUP (ORDER BY ol.LineNumber ASC) FROM [{{schema}}].[ShopOrderLines] AS ol WHERE ol.ProductId = p.ProductId AND ol.Quantity > 2) AS Descriptions
FROM [{{schema}}].[ShopProducts] AS p
WHERE p.UnitPrice > 20";

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude (Anthropic); the exact model version is not stated by my interface and I cannot verify it",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The input contains no MyBatis statements other than findResult; the seven resultMaps only describe mappings, so they become entity classes and produce no query files.",
    "Entity classes are named after the Java classes and their properties after the Java fields, which match the column names.",
    "Java Integer fields mapped to NOT NULL columns become int; nullable columns become int? or string?. Java int and boolean become int and bool.",
    "Java BigDecimal maps to decimal for DECIMAL(18,4) columns; LocalDateTime maps to DateTime for DATETIME2(3) columns.",
    "Non-nullable string properties are initialised to string.Empty so that nullable reference type analysis does not warn; this does not change any mapped value.",
    "Entity classes carry no table or schema attributes, since Dapper does not need them and the entities are plain classes; the table names and the {{schema}} placeholder appear only in the SQL text.",
    "The query class is named FindResultMapper to keep the input's mapper name, and the method is named FindResult as the caller requires.",
    "FindResult takes only the connection, because the source query has no parameters, and returns List<dynamic> because the result is a projection with the columns ProductId, ProductName and Descriptions.",
    "Each table in the SQL is written as [{{schema}}].[Table] with brackets, which is equivalent to the unbracketed form of the input for the given table names.",
    "The SQL text is kept as written: STRING_AGG with WITHIN GROUP, the correlated subquery, the filters Quantity > 2 and UnitPrice > 20, and no ORDER BY on the outer query, since the order of rows is not compared.",
    "A NULL Descriptions value, which occurs when no order line matches, is returned as null in the dynamic row, as Dapper does by default."
  ]
}
```