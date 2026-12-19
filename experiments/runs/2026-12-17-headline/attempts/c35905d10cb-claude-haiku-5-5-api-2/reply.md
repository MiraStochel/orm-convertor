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
    [Column("CustomerId")]
    public virtual int CustomerId { get; set; }

    [Required]
    [MaxLength(100)]
    [Column("Name")]
    public virtual string Name { get; set; } = null!;

    [MaxLength(400)]
    [Column("Notes")]
    public virtual string? Notes { get; set; }
}

[Table("ShopOrders", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId))]
public class ShopOrder
{
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("CompanyId")]
    public virtual int CompanyId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("OrderId")]
    public virtual int OrderId { get; set; }

    [Column("CustomerId")]
    public virtual int CustomerId { get; set; }

    [Column("PlacedAt", TypeName = "datetime2(3)")]
    public virtual DateTime PlacedAt { get; set; }

    [Column("IsCancelled")]
    public virtual bool IsCancelled { get; set; }
}

[Table("ShopOrderLines", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId), nameof(LineNumber))]
public class ShopOrderLine
{
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("CompanyId")]
    public virtual int CompanyId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("OrderId")]
    public virtual int OrderId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("LineNumber")]
    public virtual int LineNumber { get; set; }

    [Column("ProductId")]
    public virtual int ProductId { get; set; }

    [Required]
    [MaxLength(200)]
    [Column("Description")]
    public virtual string Description { get; set; } = null!;

    [Column("Quantity")]
    public virtual int Quantity { get; set; }

    [Precision(18, 4)]
    [Column("UnitPrice")]
    public virtual decimal UnitPrice { get; set; }
}

[Table("ShopOrderLineAllocations", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId), nameof(LineNumber), nameof(AllocationId))]
public class ShopOrderLineAllocation
{
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("CompanyId")]
    public virtual int CompanyId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("OrderId")]
    public virtual int OrderId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("LineNumber")]
    public virtual int LineNumber { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("AllocationId")]
    public virtual int AllocationId { get; set; }

    [Column("AllocatedQuantity")]
    public virtual int AllocatedQuantity { get; set; }

    [MaxLength(400)]
    [Column("Notes")]
    public virtual string? Notes { get; set; }
}

[Table("ShopProducts", Schema = "{{schema}}")]
public class ShopProduct
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("ProductId")]
    public virtual int ProductId { get; set; }

    [Required]
    [MaxLength(100)]
    [Column("ProductName")]
    public virtual string ProductName { get; set; } = null!;

    [Required]
    [MaxLength(32)]
    [Column("Sku", TypeName = "varchar(32)")]
    public virtual string Sku { get; set; } = null!;

    [Precision(18, 4)]
    [Column("UnitPrice")]
    public virtual decimal UnitPrice { get; set; }

    [Column("IsDiscontinued")]
    public virtual bool IsDiscontinued { get; set; }
}

[Table("ShopDepartments", Schema = "{{schema}}")]
public class ShopDepartment
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("DepartmentId")]
    public virtual int DepartmentId { get; set; }

    [Column("ParentDepartmentId")]
    public virtual int? ParentDepartmentId { get; set; }

    [Required]
    [MaxLength(100)]
    [Column("Name")]
    public virtual string Name { get; set; } = null!;
}

[Table("ShopProductLinks", Schema = "{{schema}}")]
public class ShopProductLink
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("LinkId")]
    public virtual int LinkId { get; set; }

    [Column("FromProductId")]
    public virtual int FromProductId { get; set; }

    [Column("ToProductId")]
    public virtual int ToProductId { get; set; }
}
```

FILE: FindQuantifiedComparisonOverAll.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindQuantifiedComparisonOverAllQuery
{
    public static IQueryable<ShopDepartment> FindQuantifiedComparisonOverAll(DbContext ctx)
    {
        return ctx.Set<ShopDepartment>().FromSqlRaw(
            """
            SELECT d.[DepartmentId], d.[ParentDepartmentId], d.[Name]
            FROM [{{schema}}].[ShopDepartments] AS d
            WHERE d.[DepartmentId] < ALL (
                SELECT c.[ParentDepartmentId]
                FROM [{{schema}}].[ShopDepartments] AS c
                WHERE c.[DepartmentId] > d.[DepartmentId])
            """);
    }
}
```

FILE: FindQuantifiedComparisonOverAll.sql | SqlQuery
```sql
SELECT d.[DepartmentId], d.[ParentDepartmentId], d.[Name]
FROM [{{schema}}].[ShopDepartments] AS d
WHERE d.[DepartmentId] < ALL (
    SELECT c.[ParentDepartmentId]
    FROM [{{schema}}].[ShopDepartments] AS c
    WHERE c.[DepartmentId] > d.[DepartmentId])
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Shop.cs holds all seven entity classes in one file; each class is mapped with Table, Key/PrimaryKey, DatabaseGenerated, Column, Required, MaxLength and Precision attributes, with no navigation properties because the input has none.",
    "Shop.hbm.xml has no role in the output format; its mappings are expressed through the attributes in Shop.cs, so no XML file is emitted.",
    "ShopCustomer.CustomerId is identity (DatabaseGenerated Identity); the other single keys are assigned (DatabaseGenerated None); composite keys use PrimaryKey with DatabaseGenerated None on each key property.",
    "NHibernate type AnsiString for Sku maps to VARCHAR(32), set with Column TypeName varchar(32); decimal properties map to DECIMAL(18,4) via Precision; DateTime PlacedAt maps to DATETIME2(3).",
    "Non-nullable string properties are initialised with null! to avoid nullable warnings; the caller's build keeps nullable reference types enabled.",
    "The HQL quantified comparison 'd.DepartmentId < all (subquery)' is translated as raw SQL through FromSqlRaw, not as LINQ All, because SQL ALL with NULL values in the subquery (ParentDepartmentId is nullable) yields UNKNOWN and excludes the row, whereas the LINQ All translation (NOT EXISTS over NOT predicate) would include it.",
    "The SQL text is embedded in the query file as a raw string literal and also written to FindQuantifiedComparisonOverAll.sql; both carry the {{schema}} placeholder.",
    "The query class is named FindQuantifiedComparisonOverAllQuery because a C# member cannot share the name of its enclosing type; the method keeps the name FindQuantifiedComparisonOverAll.",
    "The SELECT lists the three columns DepartmentId, ParentDepartmentId and Name, which are the columns the entity maps, so FromSqlRaw materialises whole ShopDepartment entities.",
    "No navigation or relationship is configured for the foreign keys of the input, since the input declares no navigation properties and the caller registers the classes without fluent configuration."
  ]
}
```