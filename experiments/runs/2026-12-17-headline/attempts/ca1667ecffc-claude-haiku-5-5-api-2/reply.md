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
using Dapper;
using System.Data;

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
  "model": "Claude, a model by Anthropic (exact version not stated in this conversation)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The Java classes map to entity classes in namespace Shop; the Java types are mapped from the DDL: Integer NOT NULL to int, Integer NULL (ParentDepartmentId) to int?, String NOT NULL to string, String NULL (Notes) to string?, LocalDateTime to DateTime, boolean to bool, int to int, BigDecimal to decimal.",
    "Non-nullable string properties are initialised to string.Empty to avoid nullable-reference warnings; no Dapper or other attributes are used because the column names equal the property names.",
    "ShopMapper.xml contains only resultMap definitions and no queries; its mappings are carried by the entity classes, so it produces no separate file.",
    "The only query, findLikeWithAnAnchoredPattern, is translated into FindLikeWithAnAnchoredPattern.cs with the static class FindLikeWithAnAnchoredPatternMapper; the method has no parameters beyond the connection, as the caller specifies.",
    "The source SELECT * is replaced by an explicit column list in the same order as the caller's field list (ProductId, ProductName, Sku, UnitPrice, IsDiscontinued); ShopProducts has exactly these five columns, so the rows are the same.",
    "The LIKE pattern 'W%' is kept as written; case and accent sensitivity follow the column collation, as in the source.",
    "The table is written as [{{schema}}].[ShopProducts], with the placeholder inside square brackets, matching the bracketed identifiers of the supplied DDL.",
    "The query returns List<ShopProduct> through connection.Query<ShopProduct>(sql).ToList(), with System.Linq taken from the implicit usings of the caller.",
    "Only the ShopProducts entity and the query file are needed for the query; the other entity classes are translated because every input Java file must be translated."
  ]
}
```