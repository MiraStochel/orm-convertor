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

    public string Name { get; set; } = string.Empty;

    public string? Notes { get; set; }
}
```

FILE: ShopOrder.cs | CSharpEntity
```csharp
using System;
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
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopProducts", Schema = "{{schema}}")]
public class ShopProduct
{
    [Key]
    public int ProductId { get; set; }

    public string ProductName { get; set; } = string.Empty;

    public string Sku { get; set; } = string.Empty;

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

    public string Name { get; set; } = string.Empty;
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

FILE: FindNativeSqlInCode.query.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindNativeSqlInCodeQuery
{
    public static List<dynamic> FindNativeSqlInCode(IDbConnection connection, decimal minPrice)
    {
        const string sql =
            "SELECT p.ProductId AS ProductId, p.ProductName AS ProductName FROM {{schema}}.ShopProducts AS p WHERE p.UnitPrice > @minPrice ORDER BY p.UnitPrice DESC, p.ProductId ASC";

        return connection.Query(sql, new { minPrice }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact model version not reliably known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Each entity class is written to its own file, named after the class; the entity files keep the Table attribute with Schema = \"{{schema}}\" and the Key attribute on single-key entities. Composite-key entities carry no key attribute, since Dapper core does not use one.",
    "The entity files use the System.ComponentModel.DataAnnotations and System.ComponentModel.DataAnnotations.Schema namespaces, which belong to the .NET base library and need no package. The EF Core PrimaryKey attribute is dropped, because it would require the EF Core package.",
    "Non-nullable string properties are initialised to string.Empty to avoid nullable-reference warnings; nullable columns (Notes, ParentDepartmentId) keep their nullable types.",
    "The query parameter minPrice is typed decimal, as in the source (EF Core query with decimal interpolation). The caller's integer arguments convert implicitly to decimal, so the call compiles and the comparison has the same meaning.",
    "The placeholder {{schema}} is written directly into the SQL text as a plain (non-interpolated) string, so it is replaced by the real schema before compilation. The source's interpolated {minPrice} becomes the Dapper parameter @minPrice.",
    "The query returns a projection, so the method returns List<dynamic> built from Dapper's non-generic Query over the anonymous parameter object; the columns are the aliases ProductId and ProductName.",
    "The ORDER BY clause is kept exactly as in the source (UnitPrice DESC, then ProductId ASC), so the row order matches the source query.",
    "The source's interpolation escape {{schema}} is taken as the schema placeholder, not as a literal brace, so the SQL refers to the real schema table ShopProducts.",
    "The query class is named FindNativeSqlInCodeQuery to avoid a clash with the method name FindNativeSqlInCode, which the caller invokes.",
    "The query file keeps the input's name FindNativeSqlInCode.query.cs, which ends in .cs as required by the role."
  ]
}
```