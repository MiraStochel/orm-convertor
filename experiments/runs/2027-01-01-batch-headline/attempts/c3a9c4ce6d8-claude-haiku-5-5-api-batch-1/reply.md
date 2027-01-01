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

    [Column(TypeName = "decimal(18,4)")]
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

FILE: FindResult.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindResultQuery
{
    private const string Sql = """
        SELECT COUNT(*) AS [Lines], SUM([ol].[Quantity]) AS [Quantity]
        FROM [{{schema}}].[ShopOrderLines] AS [ol]
        WHERE [ol].[Quantity] > 5
        """;

    public static IQueryable<FindResultRow> FindResult(DbContext ctx)
        => ctx.Database.SqlQueryRaw<FindResultRow>(Sql);

    public sealed class FindResultRow
    {
        public int Lines { get; set; }

        public int? Quantity { get; set; }
    }
}
```

FILE: FindResult.sql | SqlQuery
```sql
SELECT COUNT(*) AS [Lines], SUM([ol].[Quantity]) AS [Quantity]
FROM [{{schema}}].[ShopOrderLines] AS [ol]
WHERE [ol].[Quantity] > 5
```

REPORT:

```json
{
  "model": "Claude (Anthropic), exact version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "FindResult is translated as SQL through SqlQueryRaw, not LINQ, so that the aggregate without GROUP BY returns exactly one row (0 and NULL for an empty match) as the source SQL does; a GroupBy(constant) LINQ translation may not reproduce that.",
    "Quantity is int? because SUM over an empty set yields NULL in SQL Server; Lines is int because COUNT(*) never yields NULL.",
    "The query class is named FindResultQuery because a static class cannot hold a method with its own name; the method is FindResult as required.",
    "The result type FindResultRow is a public nested class of the query class, so it is not registered as an entity type.",
    "The SQL text of FindResult.cs is the same statement as FindResult.sql; the source's unbracketed {{schema}}.ShopOrderLines is bracketed as [{{schema}}].[ShopOrderLines], which has the same meaning.",
    "Entity classes carry only scalar mappings. No navigation properties and no relationship configuration are added, because the input defines none and the queries do not need them; the foreign keys in the database are therefore not modelled.",
    "ShopCustomer.CustomerId is an identity key; the other single-column keys are declared DatabaseGenerated None because the database columns have no IDENTITY property, so EF Core's convention for int keys would otherwise differ.",
    "Composite keys use the class-level PrimaryKey attribute of Microsoft.EntityFrameworkCore, with the key properties in the order of the database primary key.",
    "Column type names are set to match the database: varchar(32) for Sku, decimal(18,4) for prices, datetime2(3) for PlacedAt; string lengths come from MaxLength.",
    "Non-nullable string properties are initialised with null! to avoid nullable warnings; this changes neither the mapping nor the nullability of the columns.",
    "All entity classes stay in one file, Shop.cs, as in the input; the using directives in that file cover every attribute and System.DateTime it uses.",
    "The query file has no System, System.Collections.Generic or System.Linq usings because the caller supplies them as implicit usings."
  ]
}
```