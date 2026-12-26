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
    public int CustomerId { get; set; }

    [Required]
    [MaxLength(100)]
    [Column("Name")]
    public string Name { get; set; } = null!;

    [MaxLength(400)]
    [Column("Notes")]
    public string? Notes { get; set; }
}

[Table("ShopOrders", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId))]
public class ShopOrder
{
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("CompanyId")]
    public int CompanyId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("OrderId")]
    public int OrderId { get; set; }

    [Column("CustomerId")]
    public int CustomerId { get; set; }

    [Column("PlacedAt", TypeName = "datetime2(3)")]
    public DateTime PlacedAt { get; set; }

    [Column("IsCancelled")]
    public bool IsCancelled { get; set; }
}

[Table("ShopOrderLines", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId), nameof(LineNumber))]
public class ShopOrderLine
{
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("CompanyId")]
    public int CompanyId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("OrderId")]
    public int OrderId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("LineNumber")]
    public int LineNumber { get; set; }

    [Column("ProductId")]
    public int ProductId { get; set; }

    [Required]
    [MaxLength(200)]
    [Column("Description")]
    public string Description { get; set; } = null!;

    [Column("Quantity")]
    public int Quantity { get; set; }

    [Column("UnitPrice", TypeName = "decimal(18,4)")]
    public decimal UnitPrice { get; set; }
}

[Table("ShopOrderLineAllocations", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId), nameof(LineNumber), nameof(AllocationId))]
public class ShopOrderLineAllocation
{
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("CompanyId")]
    public int CompanyId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("OrderId")]
    public int OrderId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("LineNumber")]
    public int LineNumber { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("AllocationId")]
    public int AllocationId { get; set; }

    [Column("AllocatedQuantity")]
    public int AllocatedQuantity { get; set; }

    [MaxLength(400)]
    [Column("Notes")]
    public string? Notes { get; set; }
}

[Table("ShopProducts", Schema = "{{schema}}")]
public class ShopProduct
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("ProductId")]
    public int ProductId { get; set; }

    [Required]
    [MaxLength(100)]
    [Column("ProductName")]
    public string ProductName { get; set; } = null!;

    [Required]
    [MaxLength(32)]
    [Unicode(false)]
    [Column("Sku", TypeName = "varchar(32)")]
    public string Sku { get; set; } = null!;

    [Column("UnitPrice", TypeName = "decimal(18,4)")]
    public decimal UnitPrice { get; set; }

    [Column("IsDiscontinued")]
    public bool IsDiscontinued { get; set; }
}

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
    [MaxLength(100)]
    [Column("Name")]
    public string Name { get; set; } = null!;
}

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

FILE: FindResult.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindResultQuery
{
    [Keyless]
    public sealed class FindResultRow
    {
        public int ProductId { get; set; }
    }

    private const string Sql = """
WITH Walk AS (
    SELECT l.ToProductId AS ProductId, ',1,' + CAST(l.ToProductId AS NVARCHAR(MAX)) + ',' AS Path
    FROM [{{schema}}].[ShopProductLinks] AS l
    WHERE l.FromProductId = 1
    UNION ALL
    SELECT n.ToProductId, w.Path + CAST(n.ToProductId AS NVARCHAR(MAX)) + ','
    FROM Walk AS w
    JOIN [{{schema}}].[ShopProductLinks] AS n ON n.FromProductId = w.ProductId
    WHERE w.Path NOT LIKE '%,' + CAST(n.ToProductId AS NVARCHAR(MAX)) + ',%')
SELECT DISTINCT w.ProductId AS ProductId
FROM Walk AS w
OPTION (MAXRECURSION 10)
""";

    public static IQueryable FindResult(DbContext ctx)
    {
        return ctx.Database.SqlQueryRaw<FindResultRow>(Sql);
    }
}
```

FILE: FindResult.sql | SqlQuery
```sql
WITH Walk AS (
    SELECT l.ToProductId AS ProductId, ',1,' + CAST(l.ToProductId AS NVARCHAR(MAX)) + ',' AS Path
    FROM [{{schema}}].[ShopProductLinks] AS l
    WHERE l.FromProductId = 1
    UNION ALL
    SELECT n.ToProductId, w.Path + CAST(n.ToProductId AS NVARCHAR(MAX)) + ','
    FROM Walk AS w
    JOIN [{{schema}}].[ShopProductLinks] AS n ON n.FromProductId = w.ProductId
    WHERE w.Path NOT LIKE '%,' + CAST(n.ToProductId AS NVARCHAR(MAX)) + ',%')
SELECT DISTINCT w.ProductId AS ProductId
FROM Walk AS w
OPTION (MAXRECURSION 10)
```

REPORT:
```json
{
  "model": "Fable 5.2 (claude-fable-5-2), running as a Claude agent built on Anthropic's Claude Agent SDK",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system reminder attached by the interface that carries the user's account e-mail address; ignored and not used in the translation.",
    "Environment information supplied by the interface (working directory, platform, shell, OS version, model name, current date); ignored and not used in the translation."
  ],
  "assumptions": [
    "The source query is a recursive common table expression with OPTION (MAXRECURSION 10). LINQ in EF Core 10 cannot express a recursive CTE or a query hint, so the query is sent as raw SQL through ctx.Database.SqlQueryRaw instead of being built from ctx.Set<TEntity>().",
    "The method returns the SqlQueryRaw result with no LINQ operator on top. Any composition would make EF Core wrap the statement in a subquery, which is invalid T-SQL for a statement that starts with WITH and ends with OPTION; a caller that composes further operators on the returned IQueryable will get that error.",
    "The SQL is kept as in the source, including MAXRECURSION 10, so a walk deeper than 10 recursion levels fails with the same SQL Server error as the Dapper query.",
    "The only textual change to the SQL is that the schema and table names are bracketed as [{{schema}}].[ShopProductLinks], as in the DDL; {{schema}} is assumed to be replaced by a bare schema name without brackets or braces before compilation.",
    "The projection is materialized into the nested class FindResultQuery.FindResultRow with one public property, ProductId (int). It is placed inside the query's static class so that it is not registered as an entity type; EF Core maps it as an ad hoc unmapped keyless type. It is also marked [Keyless] so that the model would still build if the caller registered it anyway.",
    "The static class is named FindResultQuery because a C# class cannot contain a member with its own name; the method keeps the name FindResult and takes only the DbContext.",
    "The method's return type is the non-generic IQueryable, as specified for projections; the elements are FindResultRow objects read through their ProductId member.",
    "All seven classes of Shop.cs are kept in one entity file with their names and property names unchanged. Non-nullable string properties are initialized with null! to avoid nullable warnings.",
    "No navigation properties or relationships were added, because the input has none and the query does not need them; the foreign keys exist only in the database.",
    "ShopCustomers.CustomerId is mapped as an identity column. The other single-column integer keys and all composite-key columns are mapped with DatabaseGeneratedOption.None, because the DDL declares no IDENTITY on them.",
    "Column types that differ from the EF Core defaults are stated explicitly: decimal(18,4), datetime2(3) and varchar(32)."
  ]
}
```