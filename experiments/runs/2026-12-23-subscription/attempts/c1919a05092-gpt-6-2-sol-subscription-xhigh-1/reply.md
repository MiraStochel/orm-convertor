FILE: ShopCustomer.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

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
```

FILE: ShopOrderLine.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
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

    public int ProductId { get; set; }

    [Required]
    [MaxLength(200)]
    public string Description { get; set; } = null!;

    public int Quantity { get; set; }

    [Column(TypeName = "decimal(18,4)")]
    public decimal UnitPrice { get; set; }
}
```

FILE: ShopOrderLineAllocation.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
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

    [MaxLength(400)]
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

    [ForeignKey(nameof(ParentDepartmentId))]
    public ShopDepartment? parent { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = null!;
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

    public int FromProductId { get; set; }

    public int ToProductId { get; set; }
}
```

FILE: FindCustomerLabels.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindCustomerLabelsQuery
{
    public static IQueryable FindCustomerLabels(DbContext ctx)
    {
        return ctx.Set<ShopCustomer>()
            .Select(c => new
            {
                c.CustomerId,
                Label = c.Notes == null ? null : c.Name + " (" + c.Notes + ")"
            });
    }
}
```

FILE: FindProductLineDescriptions.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindProductLineDescriptionsQuery
{
    public sealed class Result
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = null!;
        public string? Descriptions { get; set; }
    }

    public static IQueryable FindProductLineDescriptions(DbContext ctx)
    {
        return ctx.Database.SqlQueryRaw<Result>(
            """
            SELECT p.[ProductId] AS [ProductId],
                   p.[ProductName] AS [ProductName],
                   (
                       SELECT STRING_AGG(ol.[Description], N'; ')
                              WITHIN GROUP (ORDER BY ol.[LineNumber] ASC)
                       FROM [{{schema}}].[ShopOrderLines] AS ol
                       WHERE ol.[ProductId] = p.[ProductId]
                         AND ol.[Quantity] > 2
                   ) AS [Descriptions]
            FROM [{{schema}}].[ShopProducts] AS p
            WHERE p.[UnitPrice] > 20
            """);
    }
}
```

FILE: FindProductLineDescriptions.sql | SqlQuery
```sql
SELECT p.[ProductId] AS [ProductId],
       p.[ProductName] AS [ProductName],
       (
           SELECT STRING_AGG(ol.[Description], N'; ')
                  WITHIN GROUP (ORDER BY ol.[LineNumber] ASC)
           FROM [{{schema}}].[ShopOrderLines] AS ol
           WHERE ol.[ProductId] = p.[ProductId]
             AND ol.[Quantity] > 2
       ) AS [Descriptions]
FROM [{{schema}}].[ShopProducts] AS p
WHERE p.[UnitPrice] > 20
```

FILE: FindParentSumByName.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindParentSumByNameQuery
{
    public sealed class Result
    {
        public string Name { get; set; } = null!;
        public long? ParentSum { get; set; }
    }

    public static IQueryable FindParentSumByName(DbContext ctx)
    {
        return ctx.Database.SqlQueryRaw<Result>(
            """
            SELECT d.[Name] AS [Name],
                   CAST(SUM(d.[ParentDepartmentId]) AS bigint) AS [ParentSum]
            FROM [{{schema}}].[ShopDepartments] AS d
            GROUP BY d.[Name]
            """);
    }
}
```

FILE: FindParentSumByName.sql | SqlQuery
```sql
SELECT d.[Name] AS [Name],
       CAST(SUM(d.[ParentDepartmentId]) AS bigint) AS [ParentSum]
FROM [{{schema}}].[ShopDepartments] AS d
GROUP BY d.[Name]
```

FILE: FindCustomersByLabel.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindCustomersByLabelQuery
{
    public static IQueryable FindCustomersByLabel(DbContext ctx)
    {
        return ctx.Set<ShopCustomer>()
            .Where(c => c.Notes != null &&
                        EF.Functions.Like(c.Name + " " + c.Notes, "%e%"))
            .Select(c => new
            {
                c.CustomerId,
                c.Name
            });
    }
}
```

FILE: FindAllocationNotes.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindAllocationNotesQuery
{
    public sealed class Result
    {
        public int CompanyId { get; set; }
        public int OrderId { get; set; }
        public int LineNumber { get; set; }
        public string? Notes { get; set; }
    }

    public static IQueryable FindAllocationNotes(DbContext ctx)
    {
        return ctx.Database.SqlQueryRaw<Result>(
            """
            SELECT a.[CompanyId] AS [CompanyId],
                   a.[OrderId] AS [OrderId],
                   a.[LineNumber] AS [LineNumber],
                   STRING_AGG(a.[Notes], N'; ')
                       WITHIN GROUP (ORDER BY a.[AllocationId] ASC) AS [Notes]
            FROM [{{schema}}].[ShopOrderLineAllocations] AS a
            GROUP BY a.[CompanyId], a.[OrderId], a.[LineNumber]
            """);
    }
}
```

FILE: FindAllocationNotes.sql | SqlQuery
```sql
SELECT a.[CompanyId] AS [CompanyId],
       a.[OrderId] AS [OrderId],
       a.[LineNumber] AS [LineNumber],
       STRING_AGG(a.[Notes], N'; ')
           WITHIN GROUP (ORDER BY a.[AllocationId] ASC) AS [Notes]
FROM [{{schema}}].[ShopOrderLineAllocations] AS a
GROUP BY a.[CompanyId], a.[OrderId], a.[LineNumber]
```

FILE: FindProductsAtOrAboveLinkSum.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindProductsAtOrAboveLinkSumQuery
{
    public static IQueryable FindProductsAtOrAboveLinkSum(DbContext ctx)
    {
        return ctx.Set<ShopProduct>()
            .FromSqlRaw(
                """
                SELECT p.[ProductId], p.[ProductName], p.[Sku],
                       p.[UnitPrice], p.[IsDiscontinued]
                FROM [{{schema}}].[ShopProducts] AS p
                WHERE p.[ProductId] >= (
                    SELECT SUM(l.[LinkId])
                    FROM [{{schema}}].[ShopProductLinks] AS l
                    WHERE l.[FromProductId] = p.[ProductId]
                )
                """)
            .Select(p => new { p.ProductId });
    }
}
```

FILE: FindProductsAtOrAboveLinkSum.sql | SqlQuery
```sql
SELECT p.[ProductId], p.[ProductName], p.[Sku],
       p.[UnitPrice], p.[IsDiscontinued]
FROM [{{schema}}].[ShopProducts] AS p
WHERE p.[ProductId] >= (
    SELECT SUM(l.[LinkId])
    FROM [{{schema}}].[ShopProductLinks] AS l
    WHERE l.[FromProductId] = p.[ProductId]
)
```

FILE: FindDisplayNames.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindDisplayNamesQuery
{
    public static IQueryable FindDisplayNames(DbContext ctx)
    {
        return ctx.Set<ShopCustomer>()
            .Select(c => new
            {
                c.CustomerId,
                DisplayName = c.Notes == null ? c.Name : c.Name + " (" + c.Notes + ")"
            });
    }
}
```

REPORT:
```json
{
  "model": "GPT-6 (Codex, exact build unavailable)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied Codex instructions, a tool and skills catalog, sandbox permissions, previously approved command prefixes, and workspace metadata for [redacted]. I ignored these as sources for the translation."
  ],
  "assumptions": [
    "Hibernate's SQL Server dialect renders JPQL concat with the null-propagating T-SQL + operator. A null Notes value therefore produces a null Label, excludes the customer from FindCustomersByLabel, and makes DisplayName fall back to Name.",
    "Hibernate renders listagg as STRING_AGG without widening the input to nvarchar(max). SQL Server skips null inputs and returns null for an empty or all-null aggregate. Equal LineNumber values in FindProductLineDescriptions have no specified relative order, so tied descriptions may appear in different orders across executions.",
    "Hibernate applies SUM directly to the int columns and reads the resulting integer as a Java Long. FindParentSumByName casts the aggregate result to bigint for the C# long? projection, preserving SQL Server's int accumulation and null behavior.",
    "The supplied Java entity files define the mapping scope. ShopOrders appears only in the database DDL and has no input entity or query reference. The Java IdClass helpers are represented by EF Core composite primary keys.",
    "ShopDepartment.parent and ParentDepartmentId share one EF Core foreign key. EF Core can write that scalar directly, whereas Hibernate assigns writes to the association. The supplied queries only read data.",
    "I did not compile or execute the translation, as requested."
  ]
}
```