FILE: ShopCustomer.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopCustomers", Schema = "{{schema}}")]
public class ShopCustomer
{
    [Key]
    [Column("CustomerId")]
    public int CustomerId { get; set; }

    [Column("Name")]
    public string? Name { get; set; }

    [Column("Notes")]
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
    [Column("CompanyId")]
    public int CompanyId { get; set; }

    [Column("OrderId")]
    public int OrderId { get; set; }

    [Column("CustomerId")]
    public int? CustomerId { get; set; }

    [Column("PlacedAt")]
    public DateTime? PlacedAt { get; set; }

    [Column("IsCancelled")]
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
    [Column("CompanyId")]
    public int CompanyId { get; set; }

    [Column("OrderId")]
    public int OrderId { get; set; }

    [Column("LineNumber")]
    public int LineNumber { get; set; }

    [Column("ProductId")]
    public int? ProductId { get; set; }

    [Column("Description")]
    public string? Description { get; set; }

    [Column("Quantity")]
    public int Quantity { get; set; }

    [Column("UnitPrice", TypeName = "decimal(18,2)")]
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
    [Column("CompanyId")]
    public int CompanyId { get; set; }

    [Column("OrderId")]
    public int OrderId { get; set; }

    [Column("LineNumber")]
    public int LineNumber { get; set; }

    [Column("AllocationId")]
    public int AllocationId { get; set; }

    [Column("AllocatedQuantity")]
    public int AllocatedQuantity { get; set; }

    [Column("Notes")]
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
    [Column("ProductId")]
    public int ProductId { get; set; }

    [Column("ProductName")]
    public string? ProductName { get; set; }

    [Column("Sku")]
    public string? Sku { get; set; }

    [Column("UnitPrice", TypeName = "decimal(18,2)")]
    public decimal? UnitPrice { get; set; }

    [Column("IsDiscontinued")]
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
    [Column("DepartmentId")]
    public int DepartmentId { get; set; }

    [Column("ParentDepartmentId")]
    public int? ParentDepartmentId { get; set; }

    [Column("Name")]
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
    [Column("LinkId")]
    public int LinkId { get; set; }

    [Column("FromProductId")]
    public int? FromProductId { get; set; }

    [Column("ToProductId")]
    public int? ToProductId { get; set; }
}
```

FILE: FindResultQuery.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindResultQuery
{
    public static IQueryable<ShopDepartment> FindResult(DbContext ctx)
    {
        IQueryable<ShopDepartment> departments = ctx.Set<ShopDepartment>();
        return departments.Where(d => departments.Any(c =>
            c.ParentDepartmentId == d.DepartmentId && d.ParentDepartmentId < c.DepartmentId));
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact version not reported by the interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The input names a table only for FindResult (ShopDepartments, in {{schema}}). The table names of the other six entities (ShopCustomers, ShopOrders, ShopOrderLines, ShopOrderLineAllocations, ShopProducts, ShopProductLinks) are assumed as the plural of the class names with the prefix Shop; they are not given by the input.",
    "Column names equal the Java field names, as the result maps in the mapper XML state.",
    "Each Java id in a resultMap is taken as a primary key column. Single keys use [Key]; composite keys use [PrimaryKey] in the order of the resultMap ids.",
    "Java primitive types (int, boolean) map to non-nullable C# types (int, bool), so their columns are assumed NOT NULL. Java object types (Integer, String, BigDecimal, LocalDateTime) map to nullable C# types, so reading a NULL does not fail.",
    "Nothing is known about column lengths, precisions or identity. BigDecimal columns are declared as decimal(18,2) in the TypeName only; no MaxLength is set. Key columns use the EF Core conventions for integer keys.",
    "The FindResult SQL is translated to an equivalent LINQ query: a row of ShopDepartments is returned when a child row c exists (c.ParentDepartmentId = d.DepartmentId) with d.ParentDepartmentId < c.DepartmentId. Since < SOME is an ANY over the subquery, this matches the source, including the exclusion of rows whose ParentDepartmentId is NULL (the comparison is UNKNOWN). DepartmentId is a key and cannot be NULL in the subquery.",
    "The query is written in LINQ, so no CSharpQuery-paired SqlQuery file is produced.",
    "The local variable 'departments' holds the IQueryable of ctx.Set<ShopDepartment>() so that EF Core translates the correlated Any as a subquery instead of evaluating ctx on the client.",
    "The query class is named FindResultQuery, in namespace Shop; the class is not an entity type, since it does not derive from an EF Core type and is not marked with Owned, ComplexType or NotMapped, but it has no entity role and no mapping attribute, so it is not mapped.",
    "Entity types are registered for all seven public entity classes; none is marked Owned, ComplexType or NotMapped."
  ]
}
```