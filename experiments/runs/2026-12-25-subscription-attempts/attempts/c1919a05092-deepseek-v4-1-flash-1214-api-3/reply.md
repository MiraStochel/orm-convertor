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
    [MaxLength(100)]
    [Column("Name", TypeName = "nvarchar(100)")]
    public string Name { get; set; } = null!;

    [MaxLength(400)]
    [Column("Notes", TypeName = "nvarchar(400)")]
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
    [Column("CompanyId")]
    public int CompanyId { get; set; }

    [Column("OrderId")]
    public int OrderId { get; set; }

    [Column("LineNumber")]
    public int LineNumber { get; set; }

    [Column("ProductId")]
    public int ProductId { get; set; }

    [Required]
    [MaxLength(200)]
    [Column("Description", TypeName = "nvarchar(200)")]
    public string Description { get; set; } = null!;

    [Column("Quantity")]
    public int Quantity { get; set; }

    [Column("UnitPrice", TypeName = "decimal(18,4)")]
    public decimal UnitPrice { get; set; }

    [NotMapped]
    public class OrderLineId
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

    [MaxLength(400)]
    [Column("Notes", TypeName = "nvarchar(400)")]
    public string? Notes { get; set; }

    [NotMapped]
    public class OrderLineAllocationId
    {
        public int? CompanyId { get; set; }
        public int? OrderId { get; set; }
        public int? LineNumber { get; set; }
        public int? AllocationId { get; set; }
    }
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
    [MaxLength(100)]
    [Column("ProductName", TypeName = "nvarchar(100)")]
    public string ProductName { get; set; } = null!;

    [Required]
    [MaxLength(32)]
    [Column("Sku", TypeName = "varchar(32)")]
    public string Sku { get; set; } = null!;

    [Column("UnitPrice", TypeName = "decimal(18,4)")]
    public decimal UnitPrice { get; set; }

    [Column("IsDiscontinued")]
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
    [Column("DepartmentId")]
    public int DepartmentId { get; set; }

    [Column("ParentDepartmentId")]
    public int? ParentDepartmentId { get; set; }

    [ForeignKey(nameof(ParentDepartmentId))]
    public ShopDepartment? parent { get; set; }

    [Required]
    [MaxLength(100)]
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
    {
        return ctx.Set<ShopCustomer>()
            .Select(c => new
            {
                CustomerId = c.CustomerId,
                Label = c.Notes == null
                    ? null
                    : c.Name + " (" + c.Notes + ")"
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
    public sealed class Row
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = null!;
        public string? Descriptions { get; set; }
    }

    public static IQueryable FindProductLineDescriptions(DbContext ctx)
    {
        const string sql = """
            SELECT
                [p].[ProductId] AS [ProductId],
                [p].[ProductName] AS [ProductName],
                (
                    SELECT STRING_AGG([ol].[Description], N'; ')
                        WITHIN GROUP (ORDER BY [ol].[LineNumber] ASC)
                    FROM [{{schema}}].[ShopOrderLines] AS [ol]
                    WHERE [ol].[ProductId] = [p].[ProductId]
                      AND [ol].[Quantity] > 2
                ) AS [Descriptions]
            FROM [{{schema}}].[ShopProducts] AS [p]
            WHERE [p].[UnitPrice] > 20
            """;

        return ctx.Database.SqlQueryRaw<Row>(sql);
    }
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
            SELECT
                [d].[Name] AS [Name],
                SUM(CAST([d].[ParentDepartmentId] AS bigint)) AS [ParentSum]
            FROM [{{schema}}].[ShopDepartments] AS [d]
            GROUP BY [d].[Name]
            """;

        return ctx.Database.SqlQueryRaw<Row>(sql);
    }
}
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
            .Where(c => c.Notes != null
                && EF.Functions.Like(c.Name + " " + c.Notes, "%e%"))
            .Select(c => new
            {
                CustomerId = c.CustomerId,
                Name = c.Name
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
            SELECT
                [a].[CompanyId] AS [CompanyId],
                [a].[OrderId] AS [OrderId],
                [a].[LineNumber] AS [LineNumber],
                STRING_AGG([a].[Notes], N'; ')
                    WITHIN GROUP (ORDER BY [a].[AllocationId] ASC) AS [Notes]
            FROM [{{schema}}].[ShopOrderLineAllocations] AS [a]
            GROUP BY [a].[CompanyId], [a].[OrderId], [a].[LineNumber]
            """;

        return ctx.Database.SqlQueryRaw<Row>(sql);
    }
}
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
            SELECT
                [p].[ProductId] AS [ProductId]
            FROM [{{schema}}].[ShopProducts] AS [p]
            WHERE CAST([p].[ProductId] AS bigint) >= (
                SELECT SUM(CAST([l].[LinkId] AS bigint))
                FROM [{{schema}}].[ShopProductLinks] AS [l]
                WHERE [l].[FromProductId] = [p].[ProductId]
            )
            """;

        return ctx.Database.SqlQueryRaw<Row>(sql);
    }
}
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
                CustomerId = c.CustomerId,
                DisplayName = c.Notes == null
                    ? c.Name
                    : c.Name + " (" + c.Notes + ")"
            });
    }
}
```

FILE: FindProductLineDescriptions.sql | SqlQuery
```sql
SELECT
    [p].[ProductId] AS [ProductId],
    [p].[ProductName] AS [ProductName],
    (
        SELECT STRING_AGG([ol].[Description], N'; ')
            WITHIN GROUP (ORDER BY [ol].[LineNumber] ASC)
        FROM [{{schema}}].[ShopOrderLines] AS [ol]
        WHERE [ol].[ProductId] = [p].[ProductId]
          AND [ol].[Quantity] > 2
    ) AS [Descriptions]
FROM [{{schema}}].[ShopProducts] AS [p]
WHERE [p].[UnitPrice] > 20
```

FILE: FindParentSumByName.sql | SqlQuery
```sql
SELECT
    [d].[Name] AS [Name],
    SUM(CAST([d].[ParentDepartmentId] AS bigint)) AS [ParentSum]
FROM [{{schema}}].[ShopDepartments] AS [d]
GROUP BY [d].[Name]
```

FILE: FindAllocationNotes.sql | SqlQuery
```sql
SELECT
    [a].[CompanyId] AS [CompanyId],
    [a].[OrderId] AS [OrderId],
    [a].[LineNumber] AS [LineNumber],
    STRING_AGG([a].[Notes], N'; ')
        WITHIN GROUP (ORDER BY [a].[AllocationId] ASC) AS [Notes]
FROM [{{schema}}].[ShopOrderLineAllocations] AS [a]
GROUP BY [a].[CompanyId], [a].[OrderId], [a].[LineNumber]
```

FILE: FindProductsAtOrAboveLinkSum.sql | SqlQuery
```sql
SELECT
    [p].[ProductId] AS [ProductId]
FROM [{{schema}}].[ShopProducts] AS [p]
WHERE CAST([p].[ProductId] AS bigint) >= (
    SELECT SUM(CAST([l].[LinkId] AS bigint))
    FROM [{{schema}}].[ShopProductLinks] AS [l]
    WHERE [l].[FromProductId] = [p].[ProductId]
)
```

REPORT:
```json
{
  "model": "OpenAI ChatGPT (exact model version not specified by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "JPQL CONCAT returns NULL when any argument is NULL; the nullable Notes cases are translated explicitly so NULL propagation is preserved.",
    "LISTAGG is translated with SQL Server STRING_AGG, ignoring NULL inputs and returning NULL when there are no non-NULL inputs, with ordering applied through WITHIN GROUP.",
    "JPQL SUM over an Integer property has a nullable Int64 result; the aggregate queries are expressed in raw SQL with BIGINT casts to preserve NULL results and match the JPQL result type.",
    "The JPA IdClass helper classes are retained as nested [NotMapped] classes because EF Core expresses composite keys directly with [PrimaryKey].",
    "ShopDepartment.parent is mapped as an optional self-referencing navigation using ParentDepartmentId as its foreign key, while ParentDepartmentId remains a queryable scalar property.",
    "Raw SQL uses column aliases matching the public properties of the projection classes and has no trailing semicolon so EF Core can compose it if required."
  ]
}
```