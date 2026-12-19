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
    public int CompanyId { get; set; }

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
    public int CompanyId { get; set; }

    public int OrderId { get; set; }

    public int LineNumber { get; set; }

    public int ProductId { get; set; }

    [Required]
    [MaxLength(200)]
    public string Description { get; set; } = null!;

    public int Quantity { get; set; }

    [Precision(18, 4)]
    public decimal UnitPrice { get; set; }
}

[Table("ShopOrderLineAllocations", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId), nameof(LineNumber), nameof(AllocationId))]
public class ShopOrderLineAllocation
{
    public int CompanyId { get; set; }

    public int OrderId { get; set; }

    public int LineNumber { get; set; }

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

    [Precision(18, 4)]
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

FILE: FindBestRowPerGroup.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindBestRowPerGroupQuery
{
    public class FindBestRowPerGroupRow
    {
        public int ProductId { get; set; }

        public int LineNumber { get; set; }

        public int Quantity { get; set; }
    }

    public static IQueryable FindBestRowPerGroup(DbContext ctx)
    {
        return ctx.Database.SqlQueryRaw<FindBestRowPerGroupRow>(
            """
            SELECT r.ProductId AS ProductId, r.LineNumber AS LineNumber, r.Quantity AS Quantity
            FROM (
                SELECT ol.ProductId AS ProductId, ol.LineNumber AS LineNumber, ol.Quantity AS Quantity,
                       ROW_NUMBER() OVER (PARTITION BY ol.ProductId ORDER BY ol.Quantity DESC, ol.LineNumber ASC) AS RowNumber
                FROM [{{schema}}].[ShopOrderLines] AS ol
            ) AS r
            WHERE r.RowNumber = 1
            """);
    }
}
```

FILE: FindBestRowPerGroup.sql | SqlQuery
```sql
SELECT r.ProductId AS ProductId, r.LineNumber AS LineNumber, r.Quantity AS Quantity
FROM (
    SELECT ol.ProductId AS ProductId, ol.LineNumber AS LineNumber, ol.Quantity AS Quantity,
           ROW_NUMBER() OVER (PARTITION BY ol.ProductId ORDER BY ol.Quantity DESC, ol.LineNumber ASC) AS RowNumber
    FROM [{{schema}}].[ShopOrderLines] AS ol
) AS r
WHERE r.RowNumber = 1
```

REPORT:
```json
{
  "model": "Claude (Anthropic); exact version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "All seven input classes are kept in one entity file Shop.cs, mapped to their tables in the schema {{schema}} with [Table].",
    "No navigation properties were added, because the input classes have none; the foreign keys of the database are therefore not mapped in EF Core, and no relationship is configured.",
    "Single-column keys that are not identity columns (ShopProducts.ProductId, ShopDepartments.DepartmentId, ShopProductLinks.LinkId) carry DatabaseGenerated(None), so EF Core does not treat them as generated keys. ShopCustomers.CustomerId is Identity.",
    "Composite keys are declared with [PrimaryKey] in the order of the database primary key constraints; their members get no DatabaseGenerated attribute, since EF Core does not generate values for composite keys.",
    "DECIMAL(18,4) columns use [Precision(18, 4)]; DATETIME2(3) uses the column type datetime2(3); VARCHAR(32) uses the column type varchar(32) with MaxLength 32; NVARCHAR lengths use MaxLength.",
    "Non-nullable reference properties are initialised with null! to avoid nullable warnings; this does not change the mapping, since they are NOT NULL columns and are required.",
    "FindBestRowPerGroup is written as SQL through SqlQueryRaw, not in LINQ, because ROW_NUMBER with PARTITION BY has no faithful LINQ form in EF Core and the source's tie-breaking must be reproduced exactly. The SQL is the same as the source's, except that the CTE is rewritten as a derived table so that the statement starts with SELECT and can be composed by EF Core without breaking.",
    "The SQL file and the SQL text inside the C# file are identical except for the C# raw string literal wrapping; {{schema}} is written in both places in the bracketed form [{{schema}}].",
    "The result type FindBestRowPerGroupRow is a public nested class inside the static class FindBestRowPerGroupQuery, so no extra top-level type is added to the query file and the type is not an entity type to register.",
    "The method returns the non-generic IQueryable, as the specification allows for projections; the actual object is an IQueryable<FindBestRowPerGroupRow> that is not executed until enumerated.",
    "Rows with ties on Quantity and LineNumber for the same ProductId across different (CompanyId, OrderId) pairs are ordered arbitrarily by ROW_NUMBER both in the source and in the translation; the translation runs the same SQL, so the choice is decided by the same server behaviour, but it is not guaranteed to match row-for-row in such ties.",
    "The namespace is Shop, from the input; the using System; directive is kept in Shop.cs as it appears in the input, although the caller also supplies System.",
    "Entity classes are kept with the same property names and types as in the input; the nullable annotations (string?, int?) are preserved to match the nullable columns."
  ]
}
```