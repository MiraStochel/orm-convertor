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

FILE: FindCaseNestedInAnElseInAProjectionQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindCaseNestedInAnElseInAProjectionQuery
{
    private const string Sql = """
        SELECT ol.LineNumber AS LineNumber,
               CASE WHEN ol.Quantity > 10 THEN 'bulk'
                    ELSE CASE WHEN ol.Quantity > 5 THEN 'several' ELSE 'single' END
               END AS Volume
        FROM {{schema}}.ShopOrderLines AS ol
        """;

    public static List<dynamic> FindCaseNestedInAnElseInAProjection(IDbConnection connection)
    {
        return connection.Query(Sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, a model by Anthropic (exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity property names are the Java field names, which equal the column names; entity classes are plain classes with no Dapper or mapping attributes.",
    "Java Integer and boolean/int/BigDecimal/LocalDateTime map to int/bool/int/decimal/DateTime; Integer fields without nullable=false (ShopDepartment.ParentDepartmentId) map to int?; String fields with nullable=false map to non-null string initialised to string.Empty; nullable String fields map to string?.",
    "The composite-key classes (CustomerOrderId, OrderLineId, OrderLineAllocationId) are not translated as separate classes; Dapper maps by column name, so the entities carry only their columns and the composite key is left to the table itself.",
    "The JPQL entity name ShopOrderLine is resolved to the table ShopOrderLines in schema {{schema}}, and the JPQL alias ol is kept in the SQL.",
    "The SQL is T-SQL: CASE expressions with the same branches as the JPQL, the column aliases LineNumber and Volume kept so that dynamic rows expose those names.",
    "The query method returns List<dynamic> from connection.Query(sql).ToList(), since the query returns a projection and takes no parameters.",
    "The query class is named FindCaseNestedInAnElseInAProjectionQuery because a C# class cannot share its name with its own member method FindCaseNestedInAnElseInAProjection.",
    "The Sql constant is a raw string literal (C# 11 and later, available in C# 14); the {{schema}} placeholder is written unquoted before the table name, as the rules require.",
    "Volume is treated as a string column in the result, since the CASE branches yield text literals; the caller compares rows as the source query returns them."
  ]
}
```