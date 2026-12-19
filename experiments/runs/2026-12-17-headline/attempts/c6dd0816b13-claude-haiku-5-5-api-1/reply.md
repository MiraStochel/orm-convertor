FILE: Shop.cs | CSharpEntity
```csharp
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop;

[Table("ShopCustomers", Schema = "{{schema}}")]
public class ShopCustomer
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int CustomerId { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(400)]
    public string? Notes { get; set; }
}

[Table("ShopOrders", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId))]
public class ShopOrder
{
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int CompanyId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int OrderId { get; set; }

    public int CustomerId { get; set; }

    [Column(TypeName = "datetime2(3)")]
    public DateTime PlacedAt { get; set; }

    public bool IsCancelled { get; set; }
}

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

    public int ProductId { get; set; }

    [Required]
    [MaxLength(200)]
    public string Description { get; set; } = string.Empty;

    public int Quantity { get; set; }

    [Column(TypeName = "decimal(18,4)")]
    public decimal UnitPrice { get; set; }
}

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

    [MaxLength(400)]
    public string? Notes { get; set; }
}

[Table("ShopProducts", Schema = "{{schema}}")]
public class ShopProduct
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int ProductId { get; set; }

    [Required]
    [MaxLength(100)]
    public string ProductName { get; set; } = string.Empty;

    [Required]
    [MaxLength(32)]
    [Column(TypeName = "varchar(32)")]
    public string Sku { get; set; } = string.Empty;

    [Column(TypeName = "decimal(18,4)")]
    public decimal UnitPrice { get; set; }

    public bool IsDiscontinued { get; set; }
}

[Table("ShopDepartments", Schema = "{{schema}}")]
public class ShopDepartment
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int DepartmentId { get; set; }

    public int? ParentDepartmentId { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;
}

[Table("ShopProductLinks", Schema = "{{schema}}")]
public class ShopProductLink
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int LinkId { get; set; }

    public int FromProductId { get; set; }

    public int ToProductId { get; set; }
}
```

FILE: FindListAggregationOverACorrelatedSubquery.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindListAggregationOverACorrelatedSubqueryQuery
{
    public sealed class FindListAggregationOverACorrelatedSubqueryRow
    {
        public int ProductId { get; set; }

        public string ProductName { get; set; } = string.Empty;

        public string? Descriptions { get; set; }
    }

    public static IQueryable<FindListAggregationOverACorrelatedSubqueryRow> FindListAggregationOverACorrelatedSubquery(DbContext ctx)
        => ctx.Database.SqlQueryRaw<FindListAggregationOverACorrelatedSubqueryRow>(
            @"SELECT p.ProductId AS ProductId, p.ProductName AS ProductName, (SELECT STRING_AGG(ol.Description, '; ') WITHIN GROUP (ORDER BY ol.LineNumber ASC) FROM {{schema}}.ShopOrderLines AS ol WHERE ol.ProductId = p.ProductId AND ol.Quantity > 2) AS Descriptions
FROM {{schema}}.ShopProducts AS p
WHERE p.UnitPrice > 20");
}
```

FILE: FindListAggregationOverACorrelatedSubquery.sql | SqlQuery
```sql
SELECT p.ProductId AS ProductId, p.ProductName AS ProductName, (SELECT STRING_AGG(ol.Description, '; ') WITHIN GROUP (ORDER BY ol.LineNumber ASC) FROM {{schema}}.ShopOrderLines AS ol WHERE ol.ProductId = p.ProductId AND ol.Quantity > 2) AS Descriptions
FROM {{schema}}.ShopProducts AS p
WHERE p.UnitPrice > 20
```

REPORT:
```json
{
  "model": "Claude (Anthropic); exact version not stated by the interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "All seven input classes are translated into one entity file, Shop.cs, in the namespace Shop, each mapped to its table in {{schema}} with a [Table] attribute.",
    "No navigation properties and no foreign-key configuration are added, because the input declares none; the entities carry scalar properties only.",
    "Composite keys use [PrimaryKey] on the class; single-column keys use [Key]. Keys that are not IDENTITY in the database (ShopProducts, ShopDepartments, ShopProductLinks, and all composite keys) are marked DatabaseGeneratedOption.None; ShopCustomers.CustomerId is marked Identity.",
    "Column types follow the database: decimal(18,4) for UnitPrice, datetime2(3) for PlacedAt, varchar(32) for Sku; string lengths follow the NVARCHAR/VARCHAR sizes via [MaxLength]; NULL columns map to nullable C# types.",
    "Non-nullable string properties are initialised to string.Empty to avoid nullable warnings; this has no effect on mapping.",
    "The query FindListAggregationOverACorrelatedSubquery is written as raw SQL through Database.SqlQueryRaw<T> rather than LINQ, so that the STRING_AGG ... WITHIN GROUP (ORDER BY ...) ordering is kept exactly as in the source; SqlQueryRaw works with a result type that is not part of the model.",
    "The SQL text is embedded in the C# query file as a verbatim string and also provided as the SqlQuery file FindListAggregationOverACorrelatedSubquery.sql; the two carry the same statement.",
    "The projection is returned as the nested public class FindListAggregationOverACorrelatedSubqueryRow with properties ProductId, ProductName and Descriptions (string?, because STRING_AGG yields NULL when no line matches), so the query method returns IQueryable of that class.",
    "The query method takes only DbContext ctx, as the calling convention states, since the source query has no parameters.",
    "The order of the result rows is not guaranteed by the source query and is not compared by the caller."
  ]
}
```