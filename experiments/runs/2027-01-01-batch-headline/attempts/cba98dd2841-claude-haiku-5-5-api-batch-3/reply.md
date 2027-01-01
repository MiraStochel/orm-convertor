FILE: ShopCustomer.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopCustomers", Schema = "{{schema}}")]
public class ShopCustomer
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int CustomerId { get; set; }

    public string? Name { get; set; }

    public string? Notes { get; set; }
}
```

FILE: ShopOrder.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop;

[Table("ShopOrders", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId))]
public class ShopOrder
{
    public int CompanyId { get; set; }

    public int OrderId { get; set; }

    public int? CustomerId { get; set; }

    public DateTime? PlacedAt { get; set; }

    public bool IsCancelled { get; set; }
}
```

FILE: ShopOrderLine.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop;

[Table("ShopOrderLines", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId), nameof(LineNumber))]
public class ShopOrderLine
{
    public int CompanyId { get; set; }

    public int OrderId { get; set; }

    public int LineNumber { get; set; }

    public int? ProductId { get; set; }

    public string? Description { get; set; }

    public int Quantity { get; set; }

    public decimal? UnitPrice { get; set; }
}
```

FILE: ShopOrderLineAllocation.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop;

[Table("ShopOrderLineAllocations", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId), nameof(LineNumber), nameof(AllocationId))]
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
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int ProductId { get; set; }

    public string? ProductName { get; set; }

    public string? Sku { get; set; }

    public decimal? UnitPrice { get; set; }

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
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int DepartmentId { get; set; }

    public int? ParentDepartmentId { get; set; }

    public string? Name { get; set; }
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
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int LinkId { get; set; }

    public int? FromProductId { get; set; }

    public int? ToProductId { get; set; }
}
```

FILE: FindResult.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindResultQuery
{
    public static IQueryable<ShopDepartment> FindResult(DbContext ctx)
    {
        IQueryable<ShopDepartment> departments = ctx.Set<ShopDepartment>();

        return departments.Where(d => departments.Any(c =>
            c.ParentDepartmentId == d.DepartmentId
            && d.ParentDepartmentId < c.DepartmentId));
    }
}
```

REPORT:
```json
{
  "model": "Claude, by Anthropic (exact version not certain)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The table names of the entities other than ShopDepartments are not given in the input. They are assumed to be the class names in plural: ShopCustomers, ShopOrders, ShopOrderLines, ShopOrderLineAllocations, ShopProducts, ShopProductLinks, following the table ShopDepartments that the input names.",
    "Column names equal the property names used in the resultMap elements of ShopMapper.xml, and these are the only column names used.",
    "Key properties are taken from the id elements of the resultMaps: ShopCustomer.CustomerId; ShopOrder.CompanyId and OrderId; ShopOrderLine.CompanyId, OrderId and LineNumber; ShopOrderLineAllocation.CompanyId, OrderId, LineNumber and AllocationId; ShopProduct.ProductId; ShopDepartment.DepartmentId; ShopProductLink.LinkId.",
    "Single-column keys are marked [Key] with DatabaseGenerated None, so that no identity assumption is made; composite keys use [PrimaryKey] with the order of the id elements. Nothing is inserted by the translated code.",
    "Java boxed types (Integer, String, BigDecimal, LocalDateTime) are mapped to nullable C# types (int?, string?, decimal?, DateTime?), and Java primitives (int, boolean) to non-nullable types (int, bool). Key properties are non-nullable int.",
    "LocalDateTime is mapped to DateTime without any conversion; the process and server run in UTC, so no time zone conversion is needed.",
    "BigDecimal is mapped to decimal without a TypeName, because the precision and scale of the SQL columns are not known. Reads are not affected by this, but the column type is not fixed by the translation.",
    "The resultMaps of ShopMapper.xml have no queries; they only describe the entities, so they produce no query file.",
    "The only query, findResult, is translated to LINQ rather than to FromSqlRaw, so no SqlQuery file is written. The SQL condition 'ParentDepartmentId < SOME (subquery)' is translated to an EXISTS over the same table with the condition ParentDepartmentId < DepartmentId of the child row, together with ChildParentDepartmentId = DepartmentId. A NULL ParentDepartmentId yields no row in both forms, and the subquery's DepartmentId is a non-null key, so the rows are the same.",
    "The query class is named FindResultQuery, because the method is named FindResult and the file is named FindResult.cs.",
    "The namespace Shop is taken from the package declarations of the Java files."
  ]
}
```