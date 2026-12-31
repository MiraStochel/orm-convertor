FILE: ShopCustomer.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopCustomers", Schema = "{{schema}}")]
public class ShopCustomer
{
    [Key]
    [Column("CustomerId")]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int CustomerId { get; set; }

    [Required]
    [Column("Name")]
    public string Name { get; set; } = null!;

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
    [Column("Description")]
    public string Description { get; set; } = null!;

    [Column("Quantity")]
    public int Quantity { get; set; }

    [Column("UnitPrice")]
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
    [Column("ProductId")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int ProductId { get; set; }

    [Required]
    [Column("ProductName")]
    public string ProductName { get; set; } = null!;

    [Required]
    [Column("Sku")]
    public string Sku { get; set; } = null!;

    [Column("UnitPrice")]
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
    [Column("DepartmentId")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int DepartmentId { get; set; }

    [Column("ParentDepartmentId")]
    [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
    public int? ParentDepartmentId { get; set; }

    [ForeignKey(nameof(ParentDepartmentId))]
    public ShopDepartment? parent { get; set; }

    [Required]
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
    [Column("LinkId")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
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
        return ctx.Database.SqlQueryRaw<Row>(
            """
            SELECT
                c.[CustomerId] AS [CustomerId],
                CONCAT(c.[Name], N' (', c.[Notes], N')') AS [Label]
            FROM [{{schema}}].[ShopCustomers] AS c
            """);
    }

    public sealed class Row
    {
        public int CustomerId { get; set; }
        public string Label { get; set; } = null!;
    }
}
```

FILE: FindCustomerLabels.sql | SqlQuery
```sql
SELECT
    c.[CustomerId] AS [CustomerId],
    CONCAT(c.[Name], N' (', c.[Notes], N')') AS [Label]
FROM [{{schema}}].[ShopCustomers] AS c
```

FILE: FindProductLineDescriptions.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindProductLineDescriptionsQuery
{
    public static IQueryable FindProductLineDescriptions(DbContext ctx)
    {
        return ctx.Database.SqlQueryRaw<Row>(
            """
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
            WHERE p.[UnitPrice] > 20
            """);
    }

    public sealed class Row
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
WHERE p.[UnitPrice] > 20
```

FILE: FindParentSumByName.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindParentSumByNameQuery
{
    public static IQueryable FindParentSumByName(DbContext ctx)
    {
        return ctx.Database.SqlQueryRaw<Row>(
            """
            SELECT
                d.[Name] AS [Name],
                SUM(d.[ParentDepartmentId]) AS [ParentSum]
            FROM [{{schema}}].[ShopDepartments] AS d
            GROUP BY d.[Name]
            """);
    }

    public sealed class Row
    {
        public string Name { get; set; } = null!;
        public int? ParentSum { get; set; }
    }
}
```

FILE: FindParentSumByName.sql | SqlQuery
```sql
SELECT
    d.[Name] AS [Name],
    SUM(d.[ParentDepartmentId]) AS [ParentSum]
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
        return ctx.Database.SqlQueryRaw<Row>(
            """
            SELECT
                c.[CustomerId] AS [CustomerId],
                c.[Name] AS [Name]
            FROM [{{schema}}].[ShopCustomers] AS c
            WHERE CONCAT(c.[Name], N' ', c.[Notes]) LIKE N'%e%'
            """);
    }

    public sealed class Row
    {
        public int CustomerId { get; set; }
        public string Name { get; set; } = null!;
    }
}
```

FILE: FindCustomersByLabel.sql | SqlQuery
```sql
SELECT
    c.[CustomerId] AS [CustomerId],
    c.[Name] AS [Name]
FROM [{{schema}}].[ShopCustomers] AS c
WHERE CONCAT(c.[Name], N' ', c.[Notes]) LIKE N'%e%'
```

FILE: FindAllocationNotes.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindAllocationNotesQuery
{
    public static IQueryable FindAllocationNotes(DbContext ctx)
    {
        return ctx.Database.SqlQueryRaw<Row>(
            """
            SELECT
                a.[CompanyId] AS [CompanyId],
                a.[OrderId] AS [OrderId],
                a.[LineNumber] AS [LineNumber],
                STRING_AGG(a.[Notes], N'; ')
                    WITHIN GROUP (ORDER BY a.[AllocationId] ASC) AS [Notes]
            FROM [{{schema}}].[ShopOrderLineAllocations] AS a
            GROUP BY a.[CompanyId], a.[OrderId], a.[LineNumber]
            """);
    }

    public sealed class Row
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
    a.[CompanyId] AS [CompanyId],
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
        return ctx.Database.SqlQueryRaw<Row>(
            """
            SELECT
                p.[ProductId] AS [ProductId]
            FROM [{{schema}}].[ShopProducts] AS p
            WHERE p.[ProductId] >= (
                SELECT SUM(l.[LinkId])
                FROM [{{schema}}].[ShopProductLinks] AS l
                WHERE l.[FromProductId] = p.[ProductId]
            )
            """);
    }

    public sealed class Row
    {
        public int ProductId { get; set; }
    }
}
```

FILE: FindProductsAtOrAboveLinkSum.sql | SqlQuery
```sql
SELECT
    p.[ProductId] AS [ProductId]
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
        return ctx.Database.SqlQueryRaw<Row>(
            """
            SELECT
                c.[CustomerId] AS [CustomerId],
                COALESCE(CONCAT(c.[Name], N' (', c.[Notes], N')'), c.[Name]) AS [DisplayName]
            FROM [{{schema}}].[ShopCustomers] AS c
            """);
    }

    public sealed class Row
    {
        public int CustomerId { get; set; }
        public string DisplayName { get; set; } = null!;
    }
}
```

FILE: FindDisplayNames.sql | SqlQuery
```sql
SELECT
    c.[CustomerId] AS [CustomerId],
    COALESCE(CONCAT(c.[Name], N' (', c.[Notes], N')'), c.[Name]) AS [DisplayName]
FROM [{{schema}}].[ShopCustomers] AS c
```

REPORT:
```json
{
  "model": "OpenAI ChatGPT (exact API model version not exposed in this interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Hibernate 7.4.5 concat on SQL Server has SQL Server CONCAT semantics, treating NULL arguments as empty strings; listagg maps to SQL Server STRING_AGG with the specified ordering.",
    "The composite JPA @IdClass keys are represented by EF Core [PrimaryKey] attributes; separate IdClass types are not needed and are omitted.",
    "ShopDepartment.ParentDepartmentId is mapped as a read-only/computed scalar property and is also used as the foreign key of the self-referencing parent navigation.",
    "Java Integer identifiers and non-null numeric columns are mapped to non-nullable C# value types; nullable numeric columns are mapped to nullable value types; BigDecimal is mapped to decimal and boolean to bool.",
    "Raw SQL via SqlQueryRaw is used for all queries to preserve the source SQL Server semantics exactly; each projection is materialized into a nested Row class whose properties have the source aliases' names."
  ]
}
```