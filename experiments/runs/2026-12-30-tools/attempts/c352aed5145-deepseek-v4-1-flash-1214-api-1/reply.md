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
    [Column("CustomerId")]
    public int CustomerId { get; set; }

    [Required]
    [Column("Name", TypeName = "nvarchar(100)")]
    public string Name { get; set; } = null!;

    [Column("Notes", TypeName = "nvarchar(400)")]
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
    [Column("ProductId")]
    public int ProductId { get; set; }

    [Required]
    [Column("ProductName", TypeName = "nvarchar(100)")]
    public string ProductName { get; set; } = null!;

    [Required]
    [Column("Sku", TypeName = "varchar(32)")]
    public string Sku { get; set; } = null!;

    [Column("UnitPrice", TypeName = "decimal(18,4)")]
    public decimal UnitPrice { get; set; }

    [Column("IsDiscontinued")]
    public bool IsDiscontinued { get; set; }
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
    [Column("CompanyId")]
    public int CompanyId { get; set; }

    [Column("OrderId")]
    public int OrderId { get; set; }

    [Column("LineNumber")]
    public int LineNumber { get; set; }

    [Column("ProductId")]
    public int ProductId { get; set; }

    [Required]
    [Column("Description", TypeName = "nvarchar(200)")]
    public string Description { get; set; } = null!;

    [Column("Quantity")]
    public int Quantity { get; set; }

    [Column("UnitPrice", TypeName = "decimal(18,4)")]
    public decimal UnitPrice { get; set; }

    [NotMapped]
    public sealed class OrderLineId
    {
        public int? CompanyId { get; set; }
        public int? OrderId { get; set; }
        public int? LineNumber { get; set; }
    }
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
    [Column("CompanyId")]
    public int CompanyId { get; set; }

    [Column("OrderId")]
    public int OrderId { get; set; }

    [Column("LineNumber")]
    public int LineNumber { get; set; }

    [Column("AllocationId")]
    public int AllocationId { get; set; }

    [Column("AllocatedQuantity")]
    public int AllocatedQuantity { get; set; }

    [Column("Notes", TypeName = "nvarchar(400)")]
    public string? Notes { get; set; }

    [NotMapped]
    public sealed class OrderLineAllocationId
    {
        public int? CompanyId { get; set; }
        public int? OrderId { get; set; }
        public int? LineNumber { get; set; }
        public int? AllocationId { get; set; }
    }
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
    [Column("DepartmentId")]
    public int DepartmentId { get; set; }

    [Column("ParentDepartmentId")]
    public int? ParentDepartmentId { get; set; }

    [ForeignKey(nameof(ParentDepartmentId))]
    public ShopDepartment? parent { get; set; }

    [Required]
    [Column("Name", TypeName = "nvarchar(100)")]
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
    [Column("LinkId")]
    public int LinkId { get; set; }

    [Column("FromProductId")]
    public int FromProductId { get; set; }

    [Column("ToProductId")]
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
        => ctx.Set<ShopCustomer>().Select(c => new
        {
            CustomerId = c.CustomerId,
            Label = c.Notes == null ? null : c.Name + " (" + c.Notes + ")"
        });
}
```

FILE: FindDisplayNames.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindDisplayNamesQuery
{
    public static IQueryable FindDisplayNames(DbContext ctx)
        => ctx.Set<ShopCustomer>().Select(c => new
        {
            CustomerId = c.CustomerId,
            DisplayName = c.Notes == null ? c.Name : c.Name + " (" + c.Notes + ")"
        });
}
```

FILE: FindCustomersByLabel.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindCustomersByLabelQuery
{
    public static IQueryable FindCustomersByLabel(DbContext ctx)
        => ctx.Set<ShopCustomer>()
            .Where(c => c.Notes != null && (c.Name + " " + c.Notes).Contains("e"))
            .Select(c => new
            {
                CustomerId = c.CustomerId,
                Name = c.Name
            });
}
```

FILE: FindParentSumByName.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindParentSumByNameQuery
{
    public sealed class Row
    {
        public string Name { get; set; } = null!;
        public long? ParentSum { get; set; }
    }

    public static IQueryable FindParentSumByName(DbContext ctx)
    {
        const string sql = """
            SELECT d.[Name] AS [Name],
                   SUM(CAST(d.[ParentDepartmentId] AS bigint)) AS [ParentSum]
            FROM [{{schema}}].[ShopDepartments] AS d
            GROUP BY d.[Name]
            """;
        return ctx.Database.SqlQueryRaw<Row>(sql);
    }
}
```

FILE: FindParentSumByName.sql | SqlQuery
```sql
SELECT d.[Name] AS [Name],
       SUM(CAST(d.[ParentDepartmentId] AS bigint)) AS [ParentSum]
FROM [{{schema}}].[ShopDepartments] AS d
GROUP BY d.[Name]
```

FILE: FindProductsAtOrAboveLinkSum.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindProductsAtOrAboveLinkSumQuery
{
    public sealed class Row
    {
        public int ProductId { get; set; }
    }

    public static IQueryable FindProductsAtOrAboveLinkSum(DbContext ctx)
    {
        const string sql = """
            SELECT p.[ProductId] AS [ProductId]
            FROM [{{schema}}].[ShopProducts] AS p
            WHERE p.[ProductId] >= (
                SELECT SUM(CAST(l.[LinkId] AS bigint))
                FROM [{{schema}}].[ShopProductLinks] AS l
                WHERE l.[FromProductId] = p.[ProductId]
            )
            """;
        return ctx.Database.SqlQueryRaw<Row>(sql);
    }
}
```

FILE: FindProductsAtOrAboveLinkSum.sql | SqlQuery
```sql
SELECT p.[ProductId] AS [ProductId]
FROM [{{schema}}].[ShopProducts] AS p
WHERE p.[ProductId] >= (
    SELECT SUM(CAST(l.[LinkId] AS bigint))
    FROM [{{schema}}].[ShopProductLinks] AS l
    WHERE l.[FromProductId] = p.[ProductId]
)
```

FILE: FindProductLineDescriptions.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindProductLineDescriptionsQuery
{
    public sealed class Row
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = null!;
        public string? Descriptions { get; set; }
    }

    public static IQueryable FindProductLineDescriptions(DbContext ctx)
    {
        const string sql = """
            SELECT p.[ProductId] AS [ProductId],
                   p.[ProductName] AS [ProductName],
                   (
                       SELECT STRING_AGG(ol.[Description], N'; ') WITHIN GROUP (ORDER BY ol.[LineNumber] ASC)
                       FROM [{{schema}}].[ShopOrderLines] AS ol
                       WHERE ol.[ProductId] = p.[ProductId] AND ol.[Quantity] > 2
                   ) AS [Descriptions]
            FROM [{{schema}}].[ShopProducts] AS p
            WHERE p.[UnitPrice] > 20
            """;
        return ctx.Database.SqlQueryRaw<Row>(sql);
    }
}
```

FILE: FindProductLineDescriptions.sql | SqlQuery
```sql
SELECT p.[ProductId] AS [ProductId],
       p.[ProductName] AS [ProductName],
       (
           SELECT STRING_AGG(ol.[Description], N'; ') WITHIN GROUP (ORDER BY ol.[LineNumber] ASC)
           FROM [{{schema}}].[ShopOrderLines] AS ol
           WHERE ol.[ProductId] = p.[ProductId] AND ol.[Quantity] > 2
       ) AS [Descriptions]
FROM [{{schema}}].[ShopProducts] AS p
WHERE p.[UnitPrice] > 20
```

FILE: FindAllocationNotes.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindAllocationNotesQuery
{
    public sealed class Row
    {
        public int CompanyId { get; set; }
        public int OrderId { get; set; }
        public int LineNumber { get; set; }
        public string? Notes { get; set; }
    }

    public static IQueryable FindAllocationNotes(DbContext ctx)
    {
        const string sql = """
            SELECT a.[CompanyId] AS [CompanyId],
                   a.[OrderId] AS [OrderId],
                   a.[LineNumber] AS [LineNumber],
                   STRING_AGG(a.[Notes], N'; ') WITHIN GROUP (ORDER BY a.[AllocationId] ASC) AS [Notes]
            FROM [{{schema}}].[ShopOrderLineAllocations] AS a
            GROUP BY a.[CompanyId], a.[OrderId], a.[LineNumber]
            """;
        return ctx.Database.SqlQueryRaw<Row>(sql);
    }
}
```

FILE: FindAllocationNotes.sql | SqlQuery
```sql
SELECT a.[CompanyId] AS [CompanyId],
       a.[OrderId] AS [OrderId],
       a.[LineNumber] AS [LineNumber],
       STRING_AGG(a.[Notes], N'; ') WITHIN GROUP (ORDER BY a.[AllocationId] ASC) AS [Notes]
FROM [{{schema}}].[ShopOrderLineAllocations] AS a
GROUP BY a.[CompanyId], a.[OrderId], a.[LineNumber]
```

REPORT:
```json
{
  "model": "Claude Sonnet 4.5",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The placeholder {{schema}} is preserved verbatim in every table annotation and SQL statement as required.",
    "JPQL concat has null-propagating semantics for this Hibernate/SQL Server configuration; the concat queries therefore explicitly preserve NULL when Notes is NULL.",
    "JPQL listagg maps to SQL Server STRING_AGG with WITHIN GROUP ordering and ignores NULL inputs.",
    "JPQL sum over Integer returns a nullable 64-bit Long; raw SQL SUM(CAST(... AS bigint)) preserves NULL for empty or all-NULL groups, matching the source query.",
    "The nested JPA IdClass types are not needed by EF Core's [PrimaryKey] mapping and are marked [NotMapped].",
    "Non-identity primary keys are marked DatabaseGeneratedOption.None, while CustomerId is mapped as an identity column."
  ]
}
```