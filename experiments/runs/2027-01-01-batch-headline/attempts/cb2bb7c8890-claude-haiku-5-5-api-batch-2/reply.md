FILE: ShopCustomer.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopCustomers", Schema = "{{schema}}")]
public class ShopCustomer
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    [Column("CustomerId")]
    public int CustomerId { get; set; }

    [Required]
    [Column("Name")]
    public string Name { get; set; } = null!;

    [Column("Notes")]
    public string? Notes { get; set; }
}
```

FILE: ShopOrder.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop;

[Table("ShopOrders", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId))]
public class ShopOrder
{
    [Column("CompanyId")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int CompanyId { get; set; }

    [Column("OrderId")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int OrderId { get; set; }

    [Required]
    [Column("CustomerId")]
    public int CustomerId { get; set; }

    [Required]
    [Column("PlacedAt")]
    public DateTime PlacedAt { get; set; }

    [Required]
    [Column("IsCancelled")]
    public bool IsCancelled { get; set; }
}
```

FILE: ShopOrderLine.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop;

[Table("ShopOrderLines", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId), nameof(LineNumber))]
public class ShopOrderLine
{
    [Column("CompanyId")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int CompanyId { get; set; }

    [Column("OrderId")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int OrderId { get; set; }

    [Column("LineNumber")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int LineNumber { get; set; }

    [Required]
    [Column("ProductId")]
    public int ProductId { get; set; }

    [Required]
    [Column("Description")]
    public string Description { get; set; } = null!;

    [Required]
    [Column("Quantity")]
    public int Quantity { get; set; }

    [Required]
    [Column("UnitPrice", TypeName = "decimal(18,2)")]
    public decimal UnitPrice { get; set; }
}
```

FILE: ShopOrderLineAllocation.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop;

[Table("ShopOrderLineAllocations", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId), nameof(LineNumber), nameof(AllocationId))]
public class ShopOrderLineAllocation
{
    [Column("CompanyId")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int CompanyId { get; set; }

    [Column("OrderId")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int OrderId { get; set; }

    [Column("LineNumber")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int LineNumber { get; set; }

    [Column("AllocationId")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int AllocationId { get; set; }

    [Required]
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
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("ProductId")]
    public int ProductId { get; set; }

    [Required]
    [Column("ProductName")]
    public string ProductName { get; set; } = null!;

    [Required]
    [Column("Sku")]
    public string Sku { get; set; } = null!;

    [Required]
    [Column("UnitPrice", TypeName = "decimal(18,2)")]
    public decimal UnitPrice { get; set; }

    [Required]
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
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("DepartmentId")]
    public int DepartmentId { get; set; }

    [Column("ParentDepartmentId")]
    public int? ParentDepartmentId { get; set; }

    [Required]
    [Column("Name")]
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
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("LinkId")]
    public int LinkId { get; set; }

    [Required]
    [Column("FromProductId")]
    public int FromProductId { get; set; }

    [Required]
    [Column("ToProductId")]
    public int ToProductId { get; set; }
}
```

FILE: FindResult.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindResultQuery
{
    public static IQueryable FindResult(DbContext ctx)
    {
        IQueryable<ShopProductLink> links = ctx.Set<ShopProductLink>();

        // Walks of exactly 1 link starting at product 1.
        IQueryable<ShopProductLink> walk = links.Where(l => l.FromProductId == 1);
        IQueryable<int> reached = walk.Select(l => l.ToProductId);

        // Walks of 2 to 11 links, each extending the previous walk by one link.
        // The depth bound mirrors the recursion limit of 10 iterations of the source query.
        for (int length = 2; length <= 11; length++)
        {
            walk = walk.Join(links, a => a.ToProductId, b => b.FromProductId, (a, b) => b);
            reached = reached.Union(walk.Select(l => l.ToProductId));
        }

        // The source query never returns product 1 (its cycle check excludes it).
        return reached
            .Where(p => p != 1)
            .Select(p => new { ProductId = p });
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
    "The recursive CTE of FindResult cannot be run through FromSqlRaw or SqlQueryRaw: EF Core wraps the raw SQL as a derived table, and SQL Server rejects WITH and OPTION inside a derived table. The translation therefore uses LINQ instead of a SqlQuery file, and no .sql file is produced.",
    "The LINQ translation unrolls the walk into flat self-joins of ShopProductLinks for 1 to 11 links. It returns the set of products reachable from product 1 with at most 11 links, excluding product 1. This equals the source result whenever the source succeeds.",
    "The source runs with OPTION (MAXRECURSION 10) (assumed to be appended by the Hibernate SQL Server dialect for the addQueryHint call). It fails when a simple path of 12 or more links from product 1 exists. The translation does not reproduce that failure and returns rows in that case. EF Core LINQ offers no query hint, so MAXRECURSION cannot be set.",
    "The cycle check of the source excludes product 1 from the result, so the translation filters ProductId 1 out.",
    "The method returns a non-generic IQueryable whose elements are anonymous objects with the member ProductId. The class holding the method is named FindResultQuery, because a class cannot share the name of its member FindResult.",
    "The nested IdClass classes (CustomerOrderId, OrderLineId, OrderLineAllocationId) are not translated. Composite keys are declared with [PrimaryKey] on the entity classes, so no key classes are needed.",
    "Composite-key and non-identity key columns are marked DatabaseGenerated None. ShopCustomer.CustomerId is marked Identity, because the Java source uses IDENTITY.",
    "Java Integer columns marked nullable=false map to int; Integer columns without nullable=false map to int? (ParentDepartmentId) or are keys (non-null int). String columns without nullable=false map to string?; the others map to non-null string with Required.",
    "LocalDateTime maps to DateTime. boolean maps to bool, int to int, and BigDecimal to decimal. Decimal properties carry TypeName decimal(18,2), which the source does not specify; the precision is an assumption. It does not change how values are read.",
    "The table names and the schema placeholder {{schema}} are applied to every table annotation, as the task requires. Entity classes do not carry foreign-key or navigation properties, because the source defines none.",
    "No SqlQuery file is produced, because the query is written in LINQ and the SQL text is not executed."
  ]
}
```