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
    [MaxLength(100)]
    [Column("Name")]
    public string Name { get; set; } = null!;

    [MaxLength(400)]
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
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("CompanyId")]
    public int CompanyId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("OrderId")]
    public int OrderId { get; set; }

    [Column("CustomerId")]
    public int CustomerId { get; set; }

    [Column("PlacedAt", TypeName = "datetime2(3)")]
    public DateTime PlacedAt { get; set; }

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
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("CompanyId")]
    public int CompanyId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("OrderId")]
    public int OrderId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("LineNumber")]
    public int LineNumber { get; set; }

    [Column("ProductId")]
    public int ProductId { get; set; }

    [Required]
    [MaxLength(200)]
    [Column("Description")]
    public string Description { get; set; } = null!;

    [Column("Quantity")]
    public int Quantity { get; set; }

    [Column("UnitPrice", TypeName = "decimal(18,4)")]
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
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("CompanyId")]
    public int CompanyId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("OrderId")]
    public int OrderId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("LineNumber")]
    public int LineNumber { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("AllocationId")]
    public int AllocationId { get; set; }

    [Column("AllocatedQuantity")]
    public int AllocatedQuantity { get; set; }

    [MaxLength(400)]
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
    [MaxLength(100)]
    [Column("ProductName")]
    public string ProductName { get; set; } = null!;

    [Required]
    [MaxLength(32)]
    [Column("Sku", TypeName = "varchar(32)")]
    public string Sku { get; set; } = null!;

    [Column("UnitPrice", TypeName = "decimal(18,4)")]
    public decimal UnitPrice { get; set; }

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
    [MaxLength(100)]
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

    [Column("FromProductId")]
    public int FromProductId { get; set; }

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
        var links = ctx.Set<ShopProductLink>();

        // Anchor of the recursive member: links leaving product 1.
        var frontier = links
            .Where(l => l.FromProductId == 1)
            .Select(l => new { ProductId = l.ToProductId, Path = ",1," + l.ToProductId.ToString() + "," });

        var all = frontier;
        var current = frontier;

        // The recursive member may run 10 times (MAXRECURSION 10), so the
        // walks of up to 11 links (anchor plus 10 recursive steps) are unrolled.
        for (int level = 2; level <= 11; level++)
        {
            current = current
                .Join(links, w => w.ProductId, n => n.FromProductId, (w, n) => new { w, n })
                .Where(x => !x.w.Path.Contains("," + x.n.ToProductId.ToString() + ","))
                .Select(x => new { ProductId = x.n.ToProductId, Path = x.w.Path + x.n.ToProductId.ToString() + "," });

            all = all.Concat(current);
        }

        return all.Select(x => new { x.ProductId }).Distinct();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic), exact version not stated by the interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The {{schema}} placeholder is written as the schema of every Table attribute, as required.",
    "The Java inner classes CustomerOrderId, OrderLineId and OrderLineAllocationId (IdClass helpers) are not translated to classes; composite keys are mapped with [PrimaryKey] on ShopOrder, ShopOrderLine and ShopOrderLineAllocation, with the key order of the IdClass fields.",
    "No navigation properties are added; the Java entities have only scalar columns, and the foreign keys of the table definitions are not mapped as relationships.",
    "Identity is set only on ShopCustomers.CustomerId; all other keys are marked DatabaseGenerated None, because the tables have no IDENTITY columns there.",
    "Column types are pinned to the table definitions where EF Core defaults would differ: decimal(18,4), datetime2(3) and varchar(32) for Sku. Java Integer ParentDepartmentId is mapped to int? and Java boolean to bool.",
    "The recursive CTE of FindResult is not written as SQL. EF Core wraps SqlQueryRaw and FromSqlRaw statements in a derived table, and a derived table cannot contain WITH or OPTION, so the recursive CTE cannot be run through them. The query is therefore written in LINQ, and no SqlQuery file is needed.",
    "The Hibernate query hint MAXRECURSION 10 is read as OPTION (MAXRECURSION 10) on the generated SQL, which allows the recursive member to run 10 times. Walks of up to 11 links are therefore unrolled (the anchor plus 10 recursive steps); this matches the rows of the source in every run where SQL Server does not raise error 530. In runs where the source raises that error, the translation returns rows instead.",
    "The path check of the source, 'Path not like %,X,%', is translated as String.Contains on the same path string with ',X,'. Both test the same token membership, because the path is delimited by commas and holds only digits.",
    "UNION ALL of the source is translated by Concat (UNION ALL), and the final DISTINCT is applied to ProductId only, so the distinct set of ProductId values is the same.",
    "The method returns the non-generic IQueryable allowed by the rules for a projection; its elements are anonymous objects with the member ProductId. The class holding the method is named FindResultQuery, because a class cannot share the name of its method.",
    "int.ToString() and string.Contains with a non-constant argument are assumed to be translated by the SQL Server provider of Entity Famework Core 10 to SQL that yields the digits of the id and CHARINDEX-based containment.",
    "The SQL Server provider is assumed to be used with its default compatibility level 150 and the given session settings; no configuration is added."
  ]
}
```