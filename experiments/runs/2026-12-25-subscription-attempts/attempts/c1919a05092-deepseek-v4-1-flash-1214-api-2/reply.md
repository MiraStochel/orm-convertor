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
    [Column("Name")]
    public string Name { get; set; } = null!;

    [MaxLength(400)]
    [Column("Notes")]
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
    [Column("ProductName")]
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
    [Column("Name")]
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
        return
            from c in ctx.Set<ShopCustomer>()
            select new
            {
                c.CustomerId,
                Label = c.Notes == null
                    ? null
                    : c.Name + " (" + c.Notes + ")"
            };
    }
}
```

FILE: FindProductLineDescriptions.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindProductLineDescriptionsQuery
{
    private const string Sql = """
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
        WHERE [p].[UnitPrice] > 20;
        """;

    public static IQueryable FindProductLineDescriptions(DbContext ctx)
    {
        return ctx.Database.SqlQueryRaw<Result>(Sql);
    }

    public sealed class Result
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = null!;
        public string? Descriptions { get; set; }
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
WHERE [p].[UnitPrice] > 20;
```

FILE: FindParentSumByName.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindParentSumByNameQuery
{
    public static IQueryable FindParentSumByName(DbContext ctx)
    {
        return
            from d in ctx.Set<ShopDepartment>()
            group d by d.Name into g
            select new
            {
                Name = g.Key,
                ParentSum = g.Sum(x => (long?)x.ParentDepartmentId)
            };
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
        return
            from c in ctx.Set<ShopCustomer>()
            where c.Notes != null
                && EF.Functions.Like(c.Name + " " + c.Notes, "%e%")
            select new
            {
                c.CustomerId,
                c.Name
            };
    }
}
```

FILE: FindAllocationNotes.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindAllocationNotesQuery
{
    private const string Sql = """
        SELECT
            [a].[CompanyId] AS [CompanyId],
            [a].[OrderId] AS [OrderId],
            [a].[LineNumber] AS [LineNumber],
            STRING_AGG([a].[Notes], N'; ')
                WITHIN GROUP (ORDER BY [a].[AllocationId] ASC) AS [Notes]
        FROM [{{schema}}].[ShopOrderLineAllocations] AS [a]
        GROUP BY [a].[CompanyId], [a].[OrderId], [a].[LineNumber];
        """;

    public static IQueryable FindAllocationNotes(DbContext ctx)
    {
        return ctx.Database.SqlQueryRaw<Result>(Sql);
    }

    public sealed class Result
    {
        public int CompanyId { get; set; }
        public int OrderId { get; set; }
        public int LineNumber { get; set; }
        public string? Notes { get; set; }
    }
}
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
GROUP BY [a].[CompanyId], [a].[OrderId], [a].[LineNumber];
```

FILE: FindProductsAtOrAboveLinkSum.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindProductsAtOrAboveLinkSumQuery
{
    public static IQueryable FindProductsAtOrAboveLinkSum(DbContext ctx)
    {
        return
            from p in ctx.Set<ShopProduct>()
            let linkSum = ctx.Set<ShopProductLink>()
                .Where(l => l.FromProductId == p.ProductId)
                .Sum(l => (long?)l.LinkId)
            where linkSum != null
                && p.ProductId >= linkSum
            select new
            {
                p.ProductId
            };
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
        return
            from c in ctx.Set<ShopCustomer>()
            select new
            {
                c.CustomerId,
                DisplayName = c.Notes == null
                    ? c.Name
                    : c.Name + " (" + c.Notes + ")"
            };
    }
}
```

REPORT:
```json
{
  "model": "OpenAI model (exact name/version not exposed by this interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "JPQL concat propagates NULL when any argument is NULL, so nullable Notes are handled explicitly before concatenation.",
    "JPQL sum over an Integer property has a Long result, so nullable Int64 sums are used for SUM projections and subqueries.",
    "The two listagg queries are executed through SqlQueryRaw using SQL Server STRING_AGG; NULL measures are ignored and an empty or all-NULL aggregate returns NULL, as SQL Server does.",
    "Composite @IdClass keys are represented with EF Core [PrimaryKey]; the Java serializable IdClass helper classes are not needed by EF Core.",
    "The ShopDepartment parent association is retained with its scalar ParentDepartmentId foreign key; no other unidirectional Java associations exist.",
    "No ShopOrder entity is emitted because no input file defines one and none of the queries require it.",
    "Query methods use the source query file base names, with enclosing static class names suffixed by Query."
  ]
}
```