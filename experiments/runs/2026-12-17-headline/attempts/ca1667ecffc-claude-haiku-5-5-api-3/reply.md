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

FILE: FindLikeWithAnAnchoredPattern.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindLikeWithAnAnchoredPatternMapper
{
    public static List<ShopProduct> FindLikeWithAnAnchoredPattern(IDbConnection connection)
    {
        const string sql = """
            SELECT p.[ProductId], p.[ProductName], p.[Sku], p.[UnitPrice], p.[IsDiscontinued]
            FROM [{{schema}}].[ShopProducts] AS p
            WHERE p.[ProductName] LIKE 'W%'
            """;

        return connection.Query<ShopProduct>(sql).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude, made by Anthropic; exact model version not stated in my context",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The only query in the input is findLikeWithAnAnchoredPattern in FindLikeWithAnAnchoredPatternMapper.xml; it becomes the single query file, with the method named FindLikeWithAnAnchoredPattern and the static class named FindLikeWithAnAnchoredPatternMapper.",
    "ShopMapper.xml contains only resultMap definitions and no queries, so it produces no query file. Dapper maps columns to properties by name, so the resultMaps are not needed; the entity classes carry the mapping.",
    "Each Java entity class becomes one C# entity class with the same name and property names, in namespace Shop.",
    "Java Integer on NOT NULL columns becomes int; Java Integer on nullable columns (ParentDepartmentId) becomes int?; nullable String columns (Notes) become string?; NOT NULL String columns become string initialized to string.Empty to avoid nullable warnings.",
    "Java int and boolean map to C# int and bool; BigDecimal (DECIMAL(18,4)) maps to decimal; LocalDateTime (DATETIME2(3)) maps to DateTime.",
    "The source SQL uses SELECT *; the translation lists the five ShopProducts columns explicitly in table order. The rows returned are the same.",
    "The LIKE pattern 'W%' is kept as written; case and accent sensitivity are determined by the database collation, as in the source.",
    "The schema placeholder is written as [{{schema}}] in the SQL text, with bracket quoting; the source used an unquoted schema-qualified name.",
    "The query takes no parameters, so Dapper is called without an anonymous parameter object, and the result is materialized with ToList().",
    "No table annotations or attributes are added, because Dapper core does not need them and no extra package is referenced.",
    "The MyBatis mapper namespaces (Shop.ShopMapper and Shop.FindLikeWithAnAnchoredPatternMapper) are not carried over as code; only the class and method names are kept."
  ]
}
```