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
    public string Name { get; set; } = null!;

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
    public string Description { get; set; } = null!;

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
    public string ProductName { get; set; } = null!;

    [Required]
    [MaxLength(32)]
    [Column(TypeName = "varchar(32)")]
    public string Sku { get; set; } = null!;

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
    public string Name { get; set; } = null!;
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

FILE: FindGroupingByAnExpression.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindGroupingByAnExpressionQuery
{
    public static IQueryable FindGroupingByAnExpression(DbContext ctx)
    {
        return ctx.Set<ShopOrder>()
            .Where(o => o.CustomerId > 0)
            .GroupBy(o => new
            {
                PlacedYear = o.PlacedAt.Year,
                o.CompanyId,
                KeyAccount = o.CustomerId == 1 ? 1 : 0
            })
            .Select(g => new
            {
                PlacedYear = g.Key.PlacedYear,
                CompanyId = g.Key.CompanyId,
                KeyAccount = g.Key.KeyAccount,
                OrderCount = g.Count()
            });
    }
}
```

REPORT:
```json
{
  "model": "Claude (Anthropic); exact model version not stated by the interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The source SQL query was translated to LINQ rather than kept as FromSqlRaw/SqlQueryRaw, so no SqlQuery file is written. The GROUP BY over YEAR(PlacedAt), CompanyId and the CASE expression is expressed as a GroupBy with the same three key expressions; EF Core is expected to translate YEAR as DATEPART(year, ...) and to emit the CASE expression in both SELECT and GROUP BY.",
    "The LINQ query is written with constant literals (1, 0, 0 in the filter), which EF Core inlines as SQL literals, so the SELECT and GROUP BY expressions match and SQL Server accepts the grouping.",
    "FindGroupingByAnExpression returns the non-generic IQueryable because its element is an anonymous type that cannot be named in a public signature; the rows carry the members PlacedYear, CompanyId, KeyAccount and OrderCount.",
    "The query class is named FindGroupingByAnExpressionQuery because a member cannot have the same name as its enclosing type (CS0542).",
    "The query has no parameters beyond DbContext ctx, as the source query has none.",
    "Entity classes are mapped to the tables in the schema {{schema}} with explicit [Table] names equal to the table names.",
    "ShopCustomer.CustomerId is an identity column and is marked DatabaseGenerated(Identity); all other key columns are marked DatabaseGenerated(None) because the tables define no identity on them.",
    "Composite primary keys are declared with [PrimaryKey] at class level, with the key column order taken from the table's primary key definitions.",
    "Non-nullable reference properties are initialized with null! so that the file compiles without nullable warnings while keeping the input's property names and types; Required and MaxLength attributes reflect the NOT NULL and length constraints.",
    "Column type names are set for the columns whose SQL types would otherwise be inferred differently: datetime2(3) for PlacedAt, decimal(18,4) for the UnitPrice columns, and varchar(32) for Sku.",
    "No navigation properties and no fluent configuration are added; foreign keys exist in the database but are not mapped as relationships, since the queries do not need them.",
    "The entity classes are all placed in one file, Shop.cs, which matches the single input file of entity classes.",
    "The translation was not compiled or executed; compatibility with EF Core 10.0.10 is based on knowledge of the API."
  ]
}
```