FILE: ShopCustomer.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopCustomers", Schema = "{{schema}}")]
public class ShopCustomer
{
    [Key]
    public int CustomerId { get; set; }
    public string Name { get; set; } = null!;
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
    public System.DateTime PlacedAt { get; set; }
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
    public string Description { get; set; } = null!;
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
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopProducts", Schema = "{{schema}}")]
public class ShopProduct
{
    [Key]
    public int ProductId { get; set; }
    public string ProductName { get; set; } = null!;
    public string Sku { get; set; } = null!;
    public decimal UnitPrice { get; set; }
    public bool IsDiscontinued { get; set; }
}
```

FILE: ShopDepartment.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopDepartments", Schema = "{{schema}}")]
public class ShopDepartment
{
    [Key]
    public int DepartmentId { get; set; }
    public int? ParentDepartmentId { get; set; }
    public string Name { get; set; } = null!;
}
```

FILE: ShopProductLink.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopProductLinks", Schema = "{{schema}}")]
public class ShopProductLink
{
    [Key]
    public int LinkId { get; set; }
    public int FromProductId { get; set; }
    public int ToProductId { get; set; }
}
```

FILE: FindCaseInAProjection.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindCaseInAProjectionQuery
{
    public static List<dynamic> FindCaseInAProjection(IDbConnection connection)
    {
        const string sql = """
            SELECT ol.LineNumber AS LineNumber,
                   CASE WHEN ol.Quantity > 5 THEN 'bulk' ELSE 'single' END AS Volume
            FROM {{schema}}.ShopOrderLines AS ol
            """;

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact version not stated in my context",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "One entity file per input entity class, seven files in total, all in namespace Shop.",
    "Entity classes keep the [Table(..., Schema = \"{{schema}}\")] annotations for mapping information; Dapper ignores them. [Key] is kept on the single-key entities.",
    "Composite primary keys (ShopOrder, ShopOrderLine, ShopOrderLineAllocation) cannot be expressed without EF Core's [PrimaryKey] attribute, which is not allowed here, so they are omitted. Dapper does not need them for reads.",
    "Non-nullable string properties are initialised with the null-forgiving operator (= null!) to avoid nullable warnings while keeping the input's non-null typing.",
    "DateTime is written as System.DateTime, so the entity file needs no using directive for System.",
    "The query FindCaseInAProjection has no parameters, as the source query has none, and takes only the IDbConnection.",
    "The query has no WHERE clause and no ORDER BY, because the source LINQ has neither; it returns every row of {{schema}}.ShopOrderLines, and the order is not compared.",
    "The conditional expression ol.Quantity > 5 ? \"bulk\" : \"single\" is translated to CASE WHEN ol.Quantity > 5 THEN 'bulk' ELSE 'single' END AS Volume, and the column is named Volume.",
    "The class holding the query method is named FindCaseInAProjectionQuery, because a class and a method cannot share a name in C#.",
    "The query uses Dapper's Query<dynamic> and returns List<dynamic>, as the query returns a projection.",
    "The SQL is written in a raw string literal with the {{schema}} placeholder left as written, without string interpolation."
  ]
}
```