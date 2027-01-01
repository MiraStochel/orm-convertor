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
    public string Description { get; set; }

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
    public string ProductName { get; set; }

    [Required]
    [MaxLength(32)]
    [Column(TypeName = "varchar(32)")]
    public string Sku { get; set; }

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
```

FILE: FindResult.cs | CSharpQuery
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop;

[NotMapped]
public class FindResultRow
{
    public int Lines { get; set; }

    public int? Quantity { get; set; }
}

public static class FindResultQuery
{
    public static IQueryable FindResult(DbContext ctx)
    {
        return ctx.Database.SqlQueryRaw<FindResultRow>(
            "SELECT COUNT(*) AS Lines, SUM([ol].[Quantity]) AS Quantity FROM [{{schema}}].[ShopOrderLines] AS [ol] WHERE [ol].[Quantity] > 5");
    }
}
```

FILE: FindResult.sql | SqlQuery
```sql
SELECT COUNT(*) AS Lines, SUM([ol].[Quantity]) AS Quantity FROM [{{schema}}].[ShopOrderLines] AS [ol] WHERE [ol].[Quantity] > 5
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact version not verifiable from within this conversation",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The placeholder {{schema}} is written unchanged in every [Table] annotation and in the SQL text, bracketed in the SQL.",
    "Single-column keys use [Key]; composite keys use [PrimaryKey] on the class, in the column order of the primary key in the DDL.",
    "Identity is declared only for ShopCustomers.CustomerId; the other integer keys are DatabaseGenerated None, matching the DDL.",
    "Column types follow the DDL through [Column(TypeName)] and [Precision]: varchar(32), datetime2(3), decimal(18,4). Lengths of string columns are given by [MaxLength].",
    "Non-nullable string properties keep the input declarations without initializers, so the compiler may report CS8618 warnings; no errors are expected.",
    "No navigation properties and no foreign-key configuration were added; the foreign keys exist only in the database. Some relationships may still be discovered by EF Core conventions, which does not change the queries.",
    "The query FindResult is written as raw SQL through SqlQueryRaw with the result class FindResultRow, marked [NotMapped] so it is not registered as an entity type.",
    "SUM over zero rows yields NULL in SQL Server, so Quantity is int? to keep the result identical to the source query in the empty case.",
    "The method is declared to return IQueryable, as the projection rule allows; the runtime object is an IQueryable<FindResultRow>.",
    "The static class is named FindResultQuery because a member cannot have the same name as its enclosing type.",
    "The SQL text is inlined in the C# file because the .sql file is neither compiled nor read at run time; the FindResult.sql file carries the same statement.",
    "The SQL statement keeps the source's column aliases Lines and Quantity, and the source's filter Quantity > 5, unchanged."
  ]
}
```