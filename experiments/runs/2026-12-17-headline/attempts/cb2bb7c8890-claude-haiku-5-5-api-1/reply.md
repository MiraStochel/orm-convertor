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

    [Column("CustomerId")]
    public int CustomerId { get; set; }

    [Column("PlacedAt")]
    public DateTime PlacedAt { get; set; }

    [Column("IsCancelled")]
    public bool IsCancelled { get; set; }

    [NotMapped]
    public class CustomerOrderId
    {
        public int CompanyId { get; set; }
        public int OrderId { get; set; }
    }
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

    [Column("ProductId")]
    public int ProductId { get; set; }

    [Required]
    [Column("Description")]
    public string Description { get; set; } = null!;

    [Column("Quantity")]
    public int Quantity { get; set; }

    [Column("UnitPrice")]
    public decimal UnitPrice { get; set; }

    [NotMapped]
    public class OrderLineId
    {
        public int CompanyId { get; set; }
        public int OrderId { get; set; }
        public int LineNumber { get; set; }
    }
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

    [Column("AllocatedQuantity")]
    public int AllocatedQuantity { get; set; }

    [Column("Notes")]
    public string? Notes { get; set; }

    [NotMapped]
    public class OrderLineAllocationId
    {
        public int CompanyId { get; set; }
        public int OrderId { get; set; }
        public int LineNumber { get; set; }
        public int AllocationId { get; set; }
    }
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

    [Column("UnitPrice")]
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

FILE: FindRecursiveWalkOfACyclicGraph.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindRecursiveWalkOfACyclicGraphQuery
{
    // Non-recursive equivalent of the recursive walk from product 1 (see report).
    private const string Sql = """
        select distinct u.ProductId
        from (
        select a1.ToProductId as ProductId
        from {{schema}}.ShopProductLinks a1
        where a1.FromProductId = 1
        union
        select a2.ToProductId as ProductId
        from {{schema}}.ShopProductLinks a1
        join {{schema}}.ShopProductLinks a2 on a2.FromProductId = a1.ToProductId
        where a1.FromProductId = 1
        union
        select a3.ToProductId as ProductId
        from {{schema}}.ShopProductLinks a1
        join {{schema}}.ShopProductLinks a2 on a2.FromProductId = a1.ToProductId
        join {{schema}}.ShopProductLinks a3 on a3.FromProductId = a2.ToProductId
        where a1.FromProductId = 1
        union
        select a4.ToProductId as ProductId
        from {{schema}}.ShopProductLinks a1
        join {{schema}}.ShopProductLinks a2 on a2.FromProductId = a1.ToProductId
        join {{schema}}.ShopProductLinks a3 on a3.FromProductId = a2.ToProductId
        join {{schema}}.ShopProductLinks a4 on a4.FromProductId = a3.ToProductId
        where a1.FromProductId = 1
        union
        select a5.ToProductId as ProductId
        from {{schema}}.ShopProductLinks a1
        join {{schema}}.ShopProductLinks a2 on a2.FromProductId = a1.ToProductId
        join {{schema}}.ShopProductLinks a3 on a3.FromProductId = a2.ToProductId
        join {{schema}}.ShopProductLinks a4 on a4.FromProductId = a3.ToProductId
        join {{schema}}.ShopProductLinks a5 on a5.FromProductId = a4.ToProductId
        where a1.FromProductId = 1
        union
        select a6.ToProductId as ProductId
        from {{schema}}.ShopProductLinks a1
        join {{schema}}.ShopProductLinks a2 on a2.FromProductId = a1.ToProductId
        join {{schema}}.ShopProductLinks a3 on a3.FromProductId = a2.ToProductId
        join {{schema}}.ShopProductLinks a4 on a4.FromProductId = a3.ToProductId
        join {{schema}}.ShopProductLinks a5 on a5.FromProductId = a4.ToProductId
        join {{schema}}.ShopProductLinks a6 on a6.FromProductId = a5.ToProductId
        where a1.FromProductId = 1
        union
        select a7.ToProductId as ProductId
        from {{schema}}.ShopProductLinks a1
        join {{schema}}.ShopProductLinks a2 on a2.FromProductId = a1.ToProductId
        join {{schema}}.ShopProductLinks a3 on a3.FromProductId = a2.ToProductId
        join {{schema}}.ShopProductLinks a4 on a4.FromProductId = a3.ToProductId
        join {{schema}}.ShopProductLinks a5 on a5.FromProductId = a4.ToProductId
        join {{schema}}.ShopProductLinks a6 on a6.FromProductId = a5.ToProductId
        join {{schema}}.ShopProductLinks a7 on a7.FromProductId = a6.ToProductId
        where a1.FromProductId = 1
        union
        select a8.ToProductId as ProductId
        from {{schema}}.ShopProductLinks a1
        join {{schema}}.ShopProductLinks a2 on a2.FromProductId = a1.ToProductId
        join {{schema}}.ShopProductLinks a3 on a3.FromProductId = a2.ToProductId
        join {{schema}}.ShopProductLinks a4 on a4.FromProductId = a3.ToProductId
        join {{schema}}.ShopProductLinks a5 on a5.FromProductId = a4.ToProductId
        join {{schema}}.ShopProductLinks a6 on a6.FromProductId = a5.ToProductId
        join {{schema}}.ShopProductLinks a7 on a7.FromProductId = a6.ToProductId
        join {{schema}}.ShopProductLinks a8 on a8.FromProductId = a7.ToProductId
        where a1.FromProductId = 1
        union
        select a9.ToProductId as ProductId
        from {{schema}}.ShopProductLinks a1
        join {{schema}}.ShopProductLinks a2 on a2.FromProductId = a1.ToProductId
        join {{schema}}.ShopProductLinks a3 on a3.FromProductId = a2.ToProductId
        join {{schema}}.ShopProductLinks a4 on a4.FromProductId = a3.ToProductId
        join {{schema}}.ShopProductLinks a5 on a5.FromProductId = a4.ToProductId
        join {{schema}}.ShopProductLinks a6 on a6.FromProductId = a5.ToProductId
        join {{schema}}.ShopProductLinks a7 on a7.FromProductId = a6.ToProductId
        join {{schema}}.ShopProductLinks a8 on a8.FromProductId = a7.ToProductId
        join {{schema}}.ShopProductLinks a9 on a9.FromProductId = a8.ToProductId
        where a1.FromProductId = 1
        union
        select a10.ToProductId as ProductId
        from {{schema}}.ShopProductLinks a1
        join {{schema}}.ShopProductLinks a2 on a2.FromProductId = a1.ToProductId
        join {{schema}}.ShopProductLinks a3 on a3.FromProductId = a2.ToProductId
        join {{schema}}.ShopProductLinks a4 on a4.FromProductId = a3.ToProductId
        join {{schema}}.ShopProductLinks a5 on a5.FromProductId = a4.ToProductId
        join {{schema}}.ShopProductLinks a6 on a6.FromProductId = a5.ToProductId
        join {{schema}}.ShopProductLinks a7 on a7.FromProductId = a6.ToProductId
        join {{schema}}.ShopProductLinks a8 on a8.FromProductId = a7.ToProductId
        join {{schema}}.ShopProductLinks a9 on a9.FromProductId = a8.ToProductId
        join {{schema}}.ShopProductLinks a10 on a10.FromProductId = a9.ToProductId
        where a1.FromProductId = 1
        union
        select a11.ToProductId as ProductId
        from {{schema}}.ShopProductLinks a1
        join {{schema}}.ShopProductLinks a2 on a2.FromProductId = a1.ToProductId
        join {{schema}}.ShopProductLinks a3 on a3.FromProductId = a2.ToProductId
        join {{schema}}.ShopProductLinks a4 on a4.FromProductId = a3.ToProductId
        join {{schema}}.ShopProductLinks a5 on a5.FromProductId = a4.ToProductId
        join {{schema}}.ShopProductLinks a6 on a6.FromProductId = a5.ToProductId
        join {{schema}}.ShopProductLinks a7 on a7.FromProductId = a6.ToProductId
        join {{schema}}.ShopProductLinks a8 on a8.FromProductId = a7.ToProductId
        join {{schema}}.ShopProductLinks a9 on a9.FromProductId = a8.ToProductId
        join {{schema}}.ShopProductLinks a10 on a10.FromProductId = a9.ToProductId
        join {{schema}}.ShopProductLinks a11 on a11.FromProductId = a10.ToProductId
        where a1.FromProductId = 1
        ) u
        where u.ProductId <> 1
           or exists (select 1 from {{schema}}.ShopProductLinks x where x.FromProductId = 1 and x.ToProductId = 1)
        """;

    public static IQueryable FindRecursiveWalkOfACyclicGraph(DbContext ctx)
    {
        return ctx.Database.SqlQueryRaw<int>(Sql).Select(p => new { ProductId = p });
    }
}
```

FILE: FindRecursiveWalkOfACyclicGraph.sql | SqlQuery
```sql
select distinct u.ProductId
from (
select a1.ToProductId as ProductId
from {{schema}}.ShopProductLinks a1
where a1.FromProductId = 1
union
select a2.ToProductId as ProductId
from {{schema}}.ShopProductLinks a1
join {{schema}}.ShopProductLinks a2 on a2.FromProductId = a1.ToProductId
where a1.FromProductId = 1
union
select a3.ToProductId as ProductId
from {{schema}}.ShopProductLinks a1
join {{schema}}.ShopProductLinks a2 on a2.FromProductId = a1.ToProductId
join {{schema}}.ShopProductLinks a3 on a3.FromProductId = a2.ToProductId
where a1.FromProductId = 1
union
select a4.ToProductId as ProductId
from {{schema}}.ShopProductLinks a1
join {{schema}}.ShopProductLinks a2 on a2.FromProductId = a1.ToProductId
join {{schema}}.ShopProductLinks a3 on a3.FromProductId = a2.ToProductId
join {{schema}}.ShopProductLinks a4 on a4.FromProductId = a3.ToProductId
where a1.FromProductId = 1
union
select a5.ToProductId as ProductId
from {{schema}}.ShopProductLinks a1
join {{schema}}.ShopProductLinks a2 on a2.FromProductId = a1.ToProductId
join {{schema}}.ShopProductLinks a3 on a3.FromProductId = a2.ToProductId
join {{schema}}.ShopProductLinks a4 on a4.FromProductId = a3.ToProductId
join {{schema}}.ShopProductLinks a5 on a5.FromProductId = a4.ToProductId
where a1.FromProductId = 1
union
select a6.ToProductId as ProductId
from {{schema}}.ShopProductLinks a1
join {{schema}}.ShopProductLinks a2 on a2.FromProductId = a1.ToProductId
join {{schema}}.ShopProductLinks a3 on a3.FromProductId = a2.ToProductId
join {{schema}}.ShopProductLinks a4 on a4.FromProductId = a3.ToProductId
join {{schema}}.ShopProductLinks a5 on a5.FromProductId = a4.ToProductId
join {{schema}}.ShopProductLinks a6 on a6.FromProductId = a5.ToProductId
where a1.FromProductId = 1
union
select a7.ToProductId as ProductId
from {{schema}}.ShopProductLinks a1
join {{schema}}.ShopProductLinks a2 on a2.FromProductId = a1.ToProductId
join {{schema}}.ShopProductLinks a3 on a3.FromProductId = a2.ToProductId
join {{schema}}.ShopProductLinks a4 on a4.FromProductId = a3.ToProductId
join {{schema}}.ShopProductLinks a5 on a5.FromProductId = a4.ToProductId
join {{schema}}.ShopProductLinks a6 on a6.FromProductId = a5.ToProductId
join {{schema}}.ShopProductLinks a7 on a7.FromProductId = a6.ToProductId
where a1.FromProductId = 1
union
select a8.ToProductId as ProductId
from {{schema}}.ShopProductLinks a1
join {{schema}}.ShopProductLinks a2 on a2.FromProductId = a1.ToProductId
join {{schema}}.ShopProductLinks a3 on a3.FromProductId = a2.ToProductId
join {{schema}}.ShopProductLinks a4 on a4.FromProductId = a3.ToProductId
join {{schema}}.ShopProductLinks a5 on a5.FromProductId = a4.ToProductId
join {{schema}}.ShopProductLinks a6 on a6.FromProductId = a5.ToProductId
join {{schema}}.ShopProductLinks a7 on a7.FromProductId = a6.ToProductId
join {{schema}}.ShopProductLinks a8 on a8.FromProductId = a7.ToProductId
where a1.FromProductId = 1
union
select a9.ToProductId as ProductId
from {{schema}}.ShopProductLinks a1
join {{schema}}.ShopProductLinks a2 on a2.FromProductId = a1.ToProductId
join {{schema}}.ShopProductLinks a3 on a3.FromProductId = a2.ToProductId
join {{schema}}.ShopProductLinks a4 on a4.FromProductId = a3.ToProductId
join {{schema}}.ShopProductLinks a5 on a5.FromProductId = a4.ToProductId
join {{schema}}.ShopProductLinks a6 on a6.FromProductId = a5.ToProductId
join {{schema}}.ShopProductLinks a7 on a7.FromProductId = a6.ToProductId
join {{schema}}.ShopProductLinks a8 on a8.FromProductId = a7.ToProductId
join {{schema}}.ShopProductLinks a9 on a9.FromProductId = a8.ToProductId
where a1.FromProductId = 1
union
select a10.ToProductId as ProductId
from {{schema}}.ShopProductLinks a1
join {{schema}}.ShopProductLinks a2 on a2.FromProductId = a1.ToProductId
join {{schema}}.ShopProductLinks a3 on a3.FromProductId = a2.ToProductId
join {{schema}}.ShopProductLinks a4 on a4.FromProductId = a3.ToProductId
join {{schema}}.ShopProductLinks a5 on a5.FromProductId = a4.ToProductId
join {{schema}}.ShopProductLinks a6 on a6.FromProductId = a5.ToProductId
join {{schema}}.ShopProductLinks a7 on a7.FromProductId = a6.ToProductId
join {{schema}}.ShopProductLinks a8 on a8.FromProductId = a7.ToProductId
join {{schema}}.ShopProductLinks a9 on a9.FromProductId = a8.ToProductId
join {{schema}}.ShopProductLinks a10 on a10.FromProductId = a9.ToProductId
where a1.FromProductId = 1
union
select a11.ToProductId as ProductId
from {{schema}}.ShopProductLinks a1
join {{schema}}.ShopProductLinks a2 on a2.FromProductId = a1.ToProductId
join {{schema}}.ShopProductLinks a3 on a3.FromProductId = a2.ToProductId
join {{schema}}.ShopProductLinks a4 on a4.FromProductId = a3.ToProductId
join {{schema}}.ShopProductLinks a5 on a5.FromProductId = a4.ToProductId
join {{schema}}.ShopProductLinks a6 on a6.FromProductId = a5.ToProductId
join {{schema}}.ShopProductLinks a7 on a7.FromProductId = a6.ToProductId
join {{schema}}.ShopProductLinks a8 on a8.FromProductId = a7.ToProductId
join {{schema}}.ShopProductLinks a9 on a9.FromProductId = a8.ToProductId
join {{schema}}.ShopProductLinks a10 on a10.FromProductId = a9.ToProductId
join {{schema}}.ShopProductLinks a11 on a11.FromProductId = a10.ToProductId
where a1.FromProductId = 1
) u
where u.ProductId <> 1
   or exists (select 1 from {{schema}}.ShopProductLinks x where x.FromProductId = 1 and x.ToProductId = 1)
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact version not stated by my interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The recursive CTE was not translated as-is. EF Core wraps FromSqlRaw/SqlQueryRaw text in a derived table, and on SQL Server a WITH clause or an OPTION clause inside a derived table is a syntax error. The query is therefore an unrolled equivalent: exact-length walks of 1 to 11 links starting at FromProductId = 1, combined with UNION.",
    "Equivalence reasoning: the source returns every ProductId v other than 1 that is reachable from 1 by at least one link, and returns 1 only when a direct link 1->1 exists (its cycle check excludes 1 as a target otherwise). The unrolled SQL returns the same set when the source succeeds, because a shortest path is simple and a simple path of the source's recursion is bounded by MAXRECURSION 10. The bound of 11 walk lengths covers this. The final WHERE clause implements the rule about 1.",
    "Not reproduced: the source fails with a MAXRECURSION error when a simple path is longer than the limit allows. The translation returns rows in that case instead of failing. The OPTION (MAXRECURSION 10) hint is dropped because it cannot appear inside a derived table, and the Path string used for cycle detection is removed because the unrolled form does not need it.",
    "The query method returns a non-generic IQueryable whose elements are anonymous objects with the member ProductId, built with SqlQueryRaw<int> and Select. The SQL is embedded as a constant in the query class, and an identical copy is in the .sql file. The class is named FindRecursiveWalkOfACyclicGraphQuery because a member cannot share the name of its enclosing class.",
    "Entity mapping: Java Integer maps to int for keys and to int? for ParentDepartmentId and the nullable Notes columns use string?. Non-null String columns use [Required] with a null-forgiving initializer. Java boolean maps to bool and BigDecimal to decimal, with no explicit column type or length because none is given in the input.",
    "Only ShopCustomer.CustomerId is identity-generated. All other keys are marked DatabaseGenerated None, which matches the input having no generation strategy.",
    "The Java IdClass key classes are kept as public nested classes marked [NotMapped], so the caller does not register them as entities. They are not used by EF Core, which takes the composite key from [PrimaryKey].",
    "The schema placeholder {{schema}} is written in every table annotation and in the SQL text, as the rules require.",
    "The translation was neither compiled nor run, and no database was queried. The correctness argument above is reasoning only."
  ]
}
```