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
    public sealed class Result
    {
        public int CustomerId { get; set; }
        public string? Label { get; set; }
    }

    public static IQueryable FindCustomerLabels(DbContext ctx)
    {
        const string sql = """
            SELECT
                [c].[CustomerId] AS [CustomerId],
                [c].[Name] + N' (' + [c].[Notes] + N')' AS [Label]
            FROM [{{schema}}].[ShopCustomers] AS [c]
            """;

        return ctx.Database.SqlQueryRaw<Result>(sql);
    }
}
```

FILE: FindCustomerLabels.sql | SqlQuery
```sql
SELECT
    [c].[CustomerId] AS [CustomerId],
    [c].[Name] + N' (' + [c].[Notes] + N')' AS [Label]
FROM [{{schema}}].[ShopCustomers] AS [c]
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

        return ctx.Database.SqlQueryRaw<Result>(sql);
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
        const string sql = """
            SELECT
                [d].[Name] AS [Name],
                SUM(CAST([d].[ParentDepartmentId] AS bigint)) AS [ParentSum]
            FROM [{{schema}}].[ShopDepartments] AS [d]
            GROUP BY [d].[Name]
            """;

        return ctx.Database.SqlQueryRaw<Result>(sql);
    }
}
```

FILE: FindParentSumByName.sql | SqlQuery
```sql
SELECT
    [d].[Name] AS [Name],
    SUM(CAST([d].[ParentDepartmentId] AS bigint)) AS [ParentSum]
FROM [{{schema}}].[ShopDepartments] AS [d]
GROUP BY [d].[Name]
```

FILE: FindCustomersByLabel.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindCustomersByLabelQuery
{
    public sealed class Result
    {
        public int CustomerId { get; set; }
        public string Name { get; set; } = null!;
    }

    public static IQueryable FindCustomersByLabel(DbContext ctx)
    {
        const string sql = """
            SELECT
                [c].[CustomerId] AS [CustomerId],
                [c].[Name] AS [Name]
            FROM [{{schema}}].[ShopCustomers] AS [c]
            WHERE ([c].[Name] + N' ' + [c].[Notes]) LIKE N'%e%'
            """;

        return ctx.Database.SqlQueryRaw<Result>(sql);
    }
}
```

FILE: FindCustomersByLabel.sql | SqlQuery
```sql
SELECT
    [c].[CustomerId] AS [CustomerId],
    [c].[Name] AS [Name]
FROM [{{schema}}].[ShopCustomers] AS [c]
WHERE ([c].[Name] + N' ' + [c].[Notes]) LIKE N'%e%'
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

        return ctx.Database.SqlQueryRaw<Result>(sql);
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
GROUP BY [a].[CompanyId], [a].[OrderId], [a].[LineNumber]
```

FILE: FindProductsAtOrAboveLinkSum.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindProductsAtOrAboveLinkSumQuery
{
    public sealed class Result
    {
        public int ProductId { get; set; }
    }

    public static IQueryable FindProductsAtOrAboveLinkSum(DbContext ctx)
    {
        const string sql = """
            SELECT [p].[ProductId] AS [ProductId]
            FROM [{{schema}}].[ShopProducts] AS [p]
            WHERE CAST([p].[ProductId] AS bigint) >= (
                SELECT SUM(CAST([l].[LinkId] AS bigint))
                FROM [{{schema}}].[ShopProductLinks] AS [l]
                WHERE [l].[FromProductId] = [p].[ProductId]
            )
            """;

        return ctx.Database.SqlQueryRaw<Result>(sql);
    }
}
```

FILE: FindProductsAtOrAboveLinkSum.sql | SqlQuery
```sql
SELECT [p].[ProductId] AS [ProductId]
FROM [{{schema}}].[ShopProducts] AS [p]
WHERE CAST([p].[ProductId] AS bigint) >= (
    SELECT SUM(CAST([l].[LinkId] AS bigint))
    FROM [{{schema}}].[ShopProductLinks] AS [l]
    WHERE [l].[FromProductId] = [p].[ProductId]
)
```

FILE: FindDisplayNames.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindDisplayNamesQuery
{
    public sealed class Result
    {
        public int CustomerId { get; set; }
        public string DisplayName { get; set; } = null!;
    }

    public static IQueryable FindDisplayNames(DbContext ctx)
    {
        const string sql = """
            SELECT
                [c].[CustomerId] AS [CustomerId],
                COALESCE([c].[Name] + N' (' + [c].[Notes] + N')', [c].[Name]) AS [DisplayName]
            FROM [{{schema}}].[ShopCustomers] AS [c]
            """;

        return ctx.Database.SqlQueryRaw<Result>(sql);
    }
}
```

FILE: FindDisplayNames.sql | SqlQuery
```sql
SELECT
    [c].[CustomerId] AS [CustomerId],
    COALESCE([c].[Name] + N' (' + [c].[Notes] + N')', [c].[Name]) AS [DisplayName]
FROM [{{schema}}].[ShopCustomers] AS [c]
```

REPORT:
```json
{
  "model": "OpenAI GPT-5",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Hibernate ORM 7.4.5's SQL Server dialect renders JPQL CONCAT as null-propagating T-SQL string concatenation, so the concat queries use T-SQL '+' rather than EF Core's null-compensating C# concatenation.",
    "Hibernate maps LISTAGG to SQL Server STRING_AGG with the specified WITHIN GROUP ordering and SQL Server's NULL-ignoring aggregate behavior.",
    "Integral JPQL SUM has a Long result type, so aggregate expressions are cast to bigint; SQL NULL is preserved when a group or subquery has no non-null values.",
    "JPA @IdClass helper classes are represented by EF Core composite primary keys through [PrimaryKey], so the nested IdClass types are not emitted as separately registered entity classes.",
    "No ShopOrder entity is created because no input entity file defines one, and none of the queries use it.",
    "The JPA insertable/updatable restriction on ShopDepartment.ParentDepartmentId does not affect read-only queries, so it is mapped as an ordinary scalar foreign-key property alongside the parent navigation."
  ]
}
```