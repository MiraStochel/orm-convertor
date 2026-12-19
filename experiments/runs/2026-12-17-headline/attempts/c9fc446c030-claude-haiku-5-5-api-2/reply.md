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
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int CompanyId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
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
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int CompanyId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int OrderId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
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
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int CompanyId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int OrderId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int LineNumber { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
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

FILE: FindCorrelatedExistsWithAJoin.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindCorrelatedExistsWithAJoinQuery
{
    public static IQueryable<ShopOrderLine> FindCorrelatedExistsWithAJoin(DbContext ctx)
    {
        IQueryable<ShopOrderLineAllocation> qualifyingAllocations =
            from a in ctx.Set<ShopOrderLineAllocation>()
            join o in ctx.Set<ShopOrder>()
                on new { a.CompanyId, a.OrderId } equals new { o.CompanyId, o.OrderId }
            where o.CustomerId > 1
            select a;

        return ctx.Set<ShopOrderLine>().Where(ol =>
            qualifyingAllocations.Any(a =>
                a.CompanyId == ol.CompanyId &&
                a.OrderId == ol.OrderId &&
                a.LineNumber == ol.LineNumber));
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic), exact version not stated",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The input gives table names only for ShopOrderLines, ShopOrderLineAllocations and ShopOrders (in the query SQL). The other four tables are assumed to be ShopCustomers, ShopProducts, ShopDepartments and ShopProductLinks, following the same plural naming.",
    "Column names are assumed to equal the Java property names (for example CompanyId, CustomerId, UnitPrice), so no [Column] attributes are written.",
    "Key columns are assumed NOT NULL and are mapped as int with DatabaseGenerated(None), so EF Core does not try to generate them.",
    "Java Integer fields that are not key fields are mapped to nullable C# types (int?). Java String fields are mapped to string?. Java BigDecimal is mapped to decimal?. Java LocalDateTime is mapped to DateTime?. Java int and boolean are mapped to non-nullable int and bool, so the database columns for Quantity, AllocatedQuantity, IsCancelled and IsDiscontinued are assumed NOT NULL.",
    "Composite keys are declared with [PrimaryKey] at class level, as the task requires. The single-column keys use [Key].",
    "No [MaxLength], [Required] or decimal precision attributes are written, because the column lengths, nullability and precision are not given. EF Core will use its SQL Server defaults for decimal (it may emit a warning that no store type is specified).",
    "The ShopMapper.xml resultMaps are the mapping of the entity classes and are not translated into separate files; the resultMap column-to-property mapping is covered by the attribute mapping on the entity classes.",
    "The only query is findCorrelatedExistsWithAJoin, written in LINQ, so no SqlQuery file is produced. The query is equivalent to: order lines for which some allocation with the same CompanyId, OrderId and LineNumber exists whose order (joined on CompanyId and OrderId) has CustomerId greater than 1. The join with ShopOrders is written as a join, and Any handles duplicate matches, so uniqueness of ShopOrders keys is not needed.",
    "A NULL CustomerId in ShopOrders gives an unknown comparison in SQL and is excluded; the C# int? comparison gives the same result.",
    "The query returns ShopOrderLine entities with all their columns, matching the SELECT * of the source query, assuming ShopOrderLines has exactly the columns of the ShopOrderLine class.",
    "The query class is named FindCorrelatedExistsWithAJoinQuery, because the class name must differ from the method name; the method name is FindCorrelatedExistsWithAJoin."
  ]
}
```