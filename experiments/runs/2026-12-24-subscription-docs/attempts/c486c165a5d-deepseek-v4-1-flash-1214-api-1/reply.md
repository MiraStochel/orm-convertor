FILE: ShopCustomer.cs | CSharpEntity
```cs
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

FILE: ShopOrderLine.cs | CSharpEntity
```cs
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
}
```

FILE: ShopOrderLineAllocation.cs | CSharpEntity
```cs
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
}
```

FILE: ShopProduct.cs | CSharpEntity
```cs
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

    [Column("IsDiscontinued", TypeName = "bit")]
    public bool IsDiscontinued { get; set; }
}
```

FILE: ShopDepartment.cs | CSharpEntity
```cs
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
```cs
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
```cs
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindCustomerLabelsQuery
{
    public static IQueryable FindCustomerLabels(DbContext ctx)
    {
        return from c in ctx.Set<ShopCustomer>()
               select new
               {
                   CustomerId = c.CustomerId,
                   Label = c.Notes != null
                       ? c.Name + " (" + c.Notes + ")"
                       : null
               };
    }
}
```

FILE: FindProductLineDescriptions.cs | CSharpQuery
```cs
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindProductLineDescriptionsQuery
{
    public static IQueryable FindProductLineDescriptions(DbContext ctx)
    {
        const string sql = """
            SELECT
                p.[ProductId] AS [ProductId],
                p.[ProductName] AS [ProductName],
                (
                    SELECT STRING_AGG(ol.[Description], N'; ')
                           WITHIN GROUP (ORDER BY ol.[LineNumber] ASC)
                    FROM [{{schema}}].[ShopOrderLines] AS ol
                    WHERE ol.[ProductId] = p.[ProductId]
                      AND ol.[Quantity] > 2
                ) AS [Descriptions]
            FROM [{{schema}}].[ShopProducts] AS p
            WHERE p.[UnitPrice] > 20;
            """;

        return ctx.Database.SqlQueryRaw<ProductLineDescriptionRow>(sql);
    }

    public sealed class ProductLineDescriptionRow
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = null!;
        public string? Descriptions { get; set; }
    }
}
```

FILE: FindParentSumByName.cs | CSharpQuery
```cs
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindParentSumByNameQuery
{
    public static IQueryable FindParentSumByName(DbContext ctx)
    {
        const string sql = """
            SELECT
                d.[Name] AS [Name],
                CAST(SUM(d.[ParentDepartmentId]) AS bigint) AS [ParentSum]
            FROM [{{schema}}].[ShopDepartments] AS d
            GROUP BY d.[Name];
            """;

        return ctx.Database.SqlQueryRaw<ParentSumByNameRow>(sql);
    }

    public sealed class ParentSumByNameRow
    {
        public string Name { get; set; } = null!;
        public long? ParentSum { get; set; }
    }
}
```

FILE: FindCustomersByLabel.cs | CSharpQuery
```cs
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindCustomersByLabelQuery
{
    public static IQueryable FindCustomersByLabel(DbContext ctx)
    {
        return from c in ctx.Set<ShopCustomer>()
               where c.Notes != null
                     && EF.Functions.Like(c.Name + " " + c.Notes, "%e%")
               select new
               {
                   CustomerId = c.CustomerId,
                   Name = c.Name
               };
    }
}
```

FILE: FindAllocationNotes.cs | CSharpQuery
```cs
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindAllocationNotesQuery
{
    public static IQueryable FindAllocationNotes(DbContext ctx)
    {
        const string sql = """
            SELECT
                a.[CompanyId] AS [CompanyId],
                a.[OrderId] AS [OrderId],
                a.[LineNumber] AS [LineNumber],
                STRING_AGG(a.[Notes], N'; ')
                    WITHIN GROUP (ORDER BY a.[AllocationId] ASC) AS [Notes]
            FROM [{{schema}}].[ShopOrderLineAllocations] AS a
            GROUP BY a.[CompanyId], a.[OrderId], a.[LineNumber];
            """;

        return ctx.Database.SqlQueryRaw<AllocationNotesRow>(sql);
    }

    public sealed class AllocationNotesRow
    {
        public int CompanyId { get; set; }
        public int OrderId { get; set; }
        public int LineNumber { get; set; }
        public string? Notes { get; set; }
    }
}
```

FILE: FindProductsAtOrAboveLinkSum.cs | CSharpQuery
```cs
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindProductsAtOrAboveLinkSumQuery
{
    public static IQueryable FindProductsAtOrAboveLinkSum(DbContext ctx)
    {
        const string sql = """
            SELECT p.[ProductId] AS [ProductId]
            FROM [{{schema}}].[ShopProducts] AS p
            WHERE p.[ProductId] >= (
                SELECT SUM(l.[LinkId])
                FROM [{{schema}}].[ShopProductLinks] AS l
                WHERE l.[FromProductId] = p.[ProductId]
            );
            """;

        return ctx.Database.SqlQueryRaw<int>(sql);
    }
}
```

FILE: FindDisplayNames.cs | CSharpQuery
```cs
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindDisplayNamesQuery
{
    public static IQueryable FindDisplayNames(DbContext ctx)
    {
        return from c in ctx.Set<ShopCustomer>()
               select new
               {
                   CustomerId = c.CustomerId,
                   DisplayName = c.Notes != null
                       ? c.Name + " (" + c.Notes + ")"
                       : c.Name
               };
    }
}
```

FILE: FindProductLineDescriptions.sql | SqlQuery
```sql
SELECT
    p.[ProductId] AS [ProductId],
    p.[ProductName] AS [ProductName],
    (
        SELECT STRING_AGG(ol.[Description], N'; ')
               WITHIN GROUP (ORDER BY ol.[LineNumber] ASC)
        FROM [{{schema}}].[ShopOrderLines] AS ol
        WHERE ol.[ProductId] = p.[ProductId]
          AND ol.[Quantity] > 2
    ) AS [Descriptions]
FROM [{{schema}}].[ShopProducts] AS p
WHERE p.[UnitPrice] > 20;
```

FILE: FindParentSumByName.sql | SqlQuery
```sql
SELECT
    d.[Name] AS [Name],
    CAST(SUM(d.[ParentDepartmentId]) AS bigint) AS [ParentSum]
FROM [{{schema}}].[ShopDepartments] AS d
GROUP BY d.[Name];
```

FILE: FindAllocationNotes.sql | SqlQuery
```sql
SELECT
    a.[CompanyId] AS [CompanyId],
    a.[OrderId] AS [OrderId],
    a.[LineNumber] AS [LineNumber],
    STRING_AGG(a.[Notes], N'; ')
        WITHIN GROUP (ORDER BY a.[AllocationId] ASC) AS [Notes]
FROM [{{schema}}].[ShopOrderLineAllocations] AS a
GROUP BY a.[CompanyId], a.[OrderId], a.[LineNumber];
```

FILE: FindProductsAtOrAboveLinkSum.sql | SqlQuery
```sql
SELECT p.[ProductId] AS [ProductId]
FROM [{{schema}}].[ShopProducts] AS p
WHERE p.[ProductId] >= (
    SELECT SUM(l.[LinkId])
    FROM [{{schema}}].[ShopProductLinks] AS l
    WHERE l.[FromProductId] = p.[ProductId]
);
```

REPORT:

```json
{
  "model": "OpenAI GPT-5",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "JPQL concat returns NULL when any argument is NULL; because only Notes is nullable, the LINQ projections and predicate guard on Notes != null to preserve that behavior.",
    "JPA @IdClass composite identifiers are represented by EF Core [PrimaryKey] attributes; the separate ID classes are not needed.",
    "ShopDepartment.parent is mapped as an optional self-referencing navigation sharing the ParentDepartmentId foreign-key column.",
    "JPQL sum over an Integer is exposed as long?; the grouped sum is cast to bigint after SQL SUM to preserve NULL for all-null groups.",
    "JPQL listagg is translated with SQL Server STRING_AGG and WITHIN GROUP using the source ordering expressions; ties in LineNumber are left unspecified as in the source query.",
    "SqlQueryRaw is used for queries involving string aggregation or aggregate subqueries, and the corresponding SQL statements are supplied as SqlQuery files.",
    "The schema placeholder {{schema}} is written literally in every table annotation and SQL table reference for replacement by the caller."
  ]
}
```