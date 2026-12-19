FILE: ShopCustomer.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopCustomers", Schema = "{{schema}}")]
public class ShopCustomer
{
    public int CustomerId { get; set; }

    public string Name { get; set; } = string.Empty;

    public string? Notes { get; set; }
}
```

FILE: ShopOrder.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopOrders", Schema = "{{schema}}")]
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
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopOrderLines", Schema = "{{schema}}")]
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
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopOrderLineAllocations", Schema = "{{schema}}")]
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
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopProducts", Schema = "{{schema}}")]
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
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopDepartments", Schema = "{{schema}}")]
public class ShopDepartment
{
    public int DepartmentId { get; set; }

    public int? ParentDepartmentId { get; set; }

    public string Name { get; set; } = string.Empty;
}
```

FILE: ShopProductLink.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopProductLinks", Schema = "{{schema}}")]
public class ShopProductLink
{
    public int LinkId { get; set; }

    public int FromProductId { get; set; }

    public int ToProductId { get; set; }
}
```

FILE: FindCaseNestedInAnElseInAProjection.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindCaseNestedInAnElseInAProjectionQuery
{
    public static List<dynamic> FindCaseNestedInAnElseInAProjection(IDbConnection connection)
    {
        const string sql = """
            SELECT ol.LineNumber AS LineNumber,
                   CASE WHEN ol.Quantity > 10 THEN 'bulk'
                        ELSE CASE WHEN ol.Quantity > 5 THEN 'several' ELSE 'single' END
                   END AS Volume
            FROM {{schema}}.ShopOrderLines AS ol
            """;

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, a model by Anthropic (exact version not disclosed in this conversation)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Each table is mapped by a [Table(name, Schema = \"{{schema}}\")] attribute from System.ComponentModel.DataAnnotations.Schema, which is part of the .NET 10 framework and needs no package; the query SQL also uses {{schema}} as the schema prefix.",
    "The composite keys (@IdClass nested classes) are not modeled as separate classes; Dapper maps by column name, and each entity class carries all its key columns as plain properties.",
    "Java Integer primary-key and non-null columns map to int; Integer columns that may be null map to int? (ShopDepartment.ParentDepartmentId) or string? for text (Notes).",
    "Java String columns declared nullable=false map to string initialized to string.Empty; nullable String columns (Notes) map to string?.",
    "Java int and boolean map to int and bool; LocalDateTime maps to DateTime; BigDecimal maps to decimal.",
    "The Java property names are kept exactly as the columns are named, since the source uses the column names as property names.",
    "The JPQL entity ShopOrderLine is read from the table ShopOrderLines, as its @Table annotation states; the JPQL alias ol is kept in the SQL.",
    "The JPQL CASE expression is translated to a T-SQL CASE with the same nesting and the same literal strings 'bulk', 'several', 'single'; the Quantity comparisons are kept unchanged.",
    "The projection is returned as List<dynamic> from connection.Query<dynamic>, with the columns named LineNumber and Volume as the SQL aliases them.",
    "The query has no ORDER BY, because the source has none and the order of rows is not compared.",
    "The query has no parameters, so the method takes only the IDbConnection."
  ]
}
```