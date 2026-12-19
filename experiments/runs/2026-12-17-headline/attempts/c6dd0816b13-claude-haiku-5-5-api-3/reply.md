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
    public string Name { get; set; }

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
    public string Description { get; set; }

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
    public string ProductName { get; set; }

    [Required]
    [MaxLength(32)]
    [Column(TypeName = "varchar(32)")]
    public string Sku { get; set; }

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
    public string Name { get; set; }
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

[NotMapped]
public class FindListAggregationOverACorrelatedSubqueryRow
{
    public int ProductId { get; set; }

    public string ProductName { get; set; }

    public string? Descriptions { get; set; }
}
```

FILE: FindListAggregationOverACorrelatedSubquery.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindListAggregationOverACorrelatedSubqueryQuery
{
    public static IQueryable<FindListAggregationOverACorrelatedSubqueryRow> FindListAggregationOverACorrelatedSubquery(DbContext ctx)
    {
        return ctx.Database.SqlQueryRaw<FindListAggregationOverACorrelatedSubqueryRow>(
            "SELECT p.ProductId AS ProductId, p.ProductName AS ProductName, (SELECT STRING_AGG(ol.Description, '; ') WITHIN GROUP (ORDER BY ol.LineNumber ASC) FROM {{schema}}.ShopOrderLines AS ol WHERE ol.ProductId = p.ProductId AND ol.Quantity > 2) AS Descriptions FROM {{schema}}.ShopProducts AS p WHERE p.UnitPrice > 20");
    }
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
  "model": "Claude, a large language model by Anthropic (exact version not supplied to me by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The input file Shop.cs is translated into one entity file, Shop.cs, holding all seven entity classes in the namespace Shop.",
    "Every table is mapped with [Table(name, Schema = \"{{schema}}\")].",
    "ShopCustomer.CustomerId is the only identity column and is mapped with DatabaseGenerated Identity. All other integer keys are mapped with DatabaseGeneratedOption.None, because the database declares them as plain INT without IDENTITY.",
    "Composite keys (ShopOrder, ShopOrderLine, ShopOrderLineAllocation) are declared with [PrimaryKey] at class level, as the task allows. Their key properties carry DatabaseGenerated None.",
    "Columns with types that EF Core would not infer from the CLR type are given explicit TypeName values: decimal(18,4), datetime2(3) and varchar(32) for Sku, which is non-Unicode.",
    "Length limits from the schema are given as MaxLength; NOT NULL string properties also carry Required; nullable columns are typed as nullable reference types or nullable value types.",
    "No navigation properties and no fluent configuration are added. Foreign keys already exist in the database and the queries do not need them in the model.",
    "The query FindListAggregationOverACorrelatedSubquery is written as SQL through ctx.Database.SqlQueryRaw, not in LINQ. The STRING_AGG ... WITHIN GROUP (ORDER BY ...) aggregate with its ordering is not reliably expressible in LINQ, so the SQL text is used as given, with the table names schema-qualified by {{schema}}.",
    "The SQL is embedded as a constant string in the query file, and the same statement is supplied again as the SqlQuery file FindListAggregationOverACorrelatedSubquery.sql.",
    "The result type FindListAggregationOverACorrelatedSubqueryRow is a plain class with ProductId, ProductName and Descriptions. It is marked [NotMapped] so that the caller does not register it as an entity type. Descriptions is nullable because STRING_AGG over an empty set returns NULL.",
    "The query class is named FindListAggregationOverACorrelatedSubqueryQuery, because a class cannot carry the same name as one of its own members.",
    "Non-nullable reference properties without initializers, as in the input, produce nullable warnings CS8618 but are not errors."
  ]
}
```