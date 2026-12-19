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
    [Column(TypeName = "varchar(32)")]
    [MaxLength(32)]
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

FILE: ProductDescription.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[NotMapped]
public class ProductDescription
{
    public int ProductId { get; set; }

    public string ProductName { get; set; } = string.Empty;

    public string? Descriptions { get; set; }
}
```

FILE: FindListAggregationOverACorrelatedSubquery.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindListAggregationOverACorrelatedSubqueryQuery
{
    private const string Sql = "SELECT p.ProductId AS ProductId, p.ProductName AS ProductName, (SELECT STRING_AGG(ol.Description, '; ') WITHIN GROUP (ORDER BY ol.LineNumber ASC) FROM {{schema}}.ShopOrderLines AS ol WHERE ol.ProductId = p.ProductId AND ol.Quantity > 2) AS Descriptions FROM {{schema}}.ShopProducts AS p WHERE p.UnitPrice > 20";

    public static IQueryable FindListAggregationOverACorrelatedSubquery(DbContext ctx)
    {
        return ctx.Database.SqlQueryRaw<ProductDescription>(Sql);
    }
}
```

FILE: FindListAggregationOverACorrelatedSubquery.sql | SqlQuery
```sql
SELECT p.ProductId AS ProductId, p.ProductName AS ProductName, (SELECT STRING_AGG(ol.Description, '; ') WITHIN GROUP (ORDER BY ol.LineNumber ASC) FROM {{schema}}.ShopOrderLines AS ol WHERE ol.ProductId = p.ProductId AND ol.Quantity > 2) AS Descriptions FROM {{schema}}.ShopProducts AS p WHERE p.UnitPrice > 20
```

REPORT:
```json
{
  "model": "Claude (Anthropic model; exact version not stated by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The query FindListAggregationOverACorrelatedSubquery is translated as raw SQL through ctx.Database.SqlQueryRaw<ProductDescription> with the source statement unchanged, so the rows (including STRING_AGG ordering and NULL for empty groups) are identical to the source; the same SQL is embedded as a C# constant and also written to the .sql file.",
    "The method returns the non-generic IQueryable, as the projection rule allows; the element type is the class ProductDescription with members ProductId, ProductName and Descriptions.",
    "ProductDescription is marked [NotMapped] so the caller does not register it as an entity type; it is a result shape only.",
    "Each entity class is named as in the input (singular) and mapped to the plural table name in the schema {{schema}}, with the table annotation written as the placeholder.",
    "Single-column keys of ShopProducts, ShopDepartments, ShopProductLinks and the composite-key columns are marked DatabaseGenerated None because the tables have no identity; ShopCustomers.CustomerId is marked Identity.",
    "Composite keys are declared with the PrimaryKey attribute of Microsoft.EntityFrameworkCore on the class, with the key columns in the order of the table primary key.",
    "Column types are set with TypeName to match the SQL Server definitions: varchar(32) for Sku, decimal(18,4) for UnitPrice, datetime2(3) for PlacedAt; string lengths are set with MaxLength.",
    "Foreign keys are not mapped as navigation properties; the entity classes keep only the scalar properties of the input, so no relationships are configured.",
    "Non-nullable string properties are initialized to string.Empty to avoid nullable warnings; EF Core overwrites these values when reading rows.",
    "The input's implicit System usings are supplied by the caller, but using System; is kept in Shop.cs because DateTime is used there."
  ]
}
```