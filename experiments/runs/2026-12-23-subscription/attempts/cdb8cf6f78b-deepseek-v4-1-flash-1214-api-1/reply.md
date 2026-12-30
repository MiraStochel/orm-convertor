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
    public virtual int CustomerId { get; set; }

    [Required]
    [MaxLength(100)]
    [Column("Name")]
    public virtual string Name { get; set; } = null!;

    [MaxLength(400)]
    [Column("Notes")]
    public virtual string? Notes { get; set; }
}

[Serializable]
[Table("ShopOrders", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId))]
public class ShopOrder
{
    [Column("CompanyId")]
    public virtual int CompanyId { get; set; }

    [Column("OrderId")]
    public virtual int OrderId { get; set; }

    [Column("CustomerId")]
    public virtual int CustomerId { get; set; }

    [Column("PlacedAt", TypeName = "datetime2(3)")]
    public virtual DateTime PlacedAt { get; set; }

    [Column("IsCancelled")]
    public virtual bool IsCancelled { get; set; }

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj))
        {
            return true;
        }

        if (obj is not ShopOrder other)
        {
            return false;
        }

        return Equals(CompanyId, other.CompanyId)
            && Equals(OrderId, other.OrderId);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(CompanyId, OrderId);
    }
}

[Serializable]
[Table("ShopOrderLines", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId), nameof(LineNumber))]
public class ShopOrderLine
{
    [Column("CompanyId")]
    public virtual int CompanyId { get; set; }

    [Column("OrderId")]
    public virtual int OrderId { get; set; }

    [Column("LineNumber")]
    public virtual int LineNumber { get; set; }

    [Column("ProductId")]
    public virtual int ProductId { get; set; }

    [Required]
    [MaxLength(200)]
    [Column("Description")]
    public virtual string Description { get; set; } = null!;

    [Column("Quantity")]
    public virtual int Quantity { get; set; }

    [Column("UnitPrice", TypeName = "decimal(18,4)")]
    public virtual decimal UnitPrice { get; set; }

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj))
        {
            return true;
        }

        if (obj is not ShopOrderLine other)
        {
            return false;
        }

        return Equals(CompanyId, other.CompanyId)
            && Equals(OrderId, other.OrderId)
            && Equals(LineNumber, other.LineNumber);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(CompanyId, OrderId, LineNumber);
    }
}

[Serializable]
[Table("ShopOrderLineAllocations", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId), nameof(LineNumber), nameof(AllocationId))]
public class ShopOrderLineAllocation
{
    [Column("CompanyId")]
    public virtual int CompanyId { get; set; }

    [Column("OrderId")]
    public virtual int OrderId { get; set; }

    [Column("LineNumber")]
    public virtual int LineNumber { get; set; }

    [Column("AllocationId")]
    public virtual int AllocationId { get; set; }

    [Column("AllocatedQuantity")]
    public virtual int AllocatedQuantity { get; set; }

    [MaxLength(400)]
    [Column("Notes")]
    public virtual string? Notes { get; set; }

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj))
        {
            return true;
        }

        if (obj is not ShopOrderLineAllocation other)
        {
            return false;
        }

        return Equals(CompanyId, other.CompanyId)
            && Equals(OrderId, other.OrderId)
            && Equals(LineNumber, other.LineNumber)
            && Equals(AllocationId, other.AllocationId);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(CompanyId, OrderId, LineNumber, AllocationId);
    }
}

[Table("ShopProducts", Schema = "{{schema}}")]
public class ShopProduct
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("ProductId")]
    public virtual int ProductId { get; set; }

    [Required]
    [MaxLength(100)]
    [Column("ProductName")]
    public virtual string ProductName { get; set; } = null!;

    [Required]
    [MaxLength(32)]
    [Column("Sku", TypeName = "varchar(32)")]
    public virtual string Sku { get; set; } = null!;

    [Column("UnitPrice", TypeName = "decimal(18,4)")]
    public virtual decimal UnitPrice { get; set; }

    [Column("IsDiscontinued")]
    public virtual bool IsDiscontinued { get; set; }
}

[Table("ShopDepartments", Schema = "{{schema}}")]
public class ShopDepartment
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("DepartmentId")]
    public virtual int DepartmentId { get; set; }

    [Column("ParentDepartmentId")]
    public virtual int? ParentDepartmentId { get; set; }

    [ForeignKey(nameof(ParentDepartmentId))]
    public virtual ShopDepartment? Parent { get; set; }

    [Required]
    [MaxLength(100)]
    [Column("Name")]
    public virtual string Name { get; set; } = null!;
}

[Table("ShopProductLinks", Schema = "{{schema}}")]
public class ShopProductLink
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("LinkId")]
    public virtual int LinkId { get; set; }

    [Column("FromProductId")]
    public virtual int FromProductId { get; set; }

    [Column("ToProductId")]
    public virtual int ToProductId { get; set; }
}
```

FILE: FindDepartmentParents.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindDepartmentParentsQuery
{
    public static IQueryable FindDepartmentParents(DbContext ctx)
    {
        return from d in ctx.Set<ShopDepartment>()
               join p in ctx.Set<ShopDepartment>()
                   on d.ParentDepartmentId equals (int?)p.DepartmentId
               select new
               {
                   DepartmentId = d.DepartmentId,
                   ParentName = p.Name
               };
    }
}
```

FILE: FindAverageByProduct.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindAverageByProductQuery
{
    public static IQueryable FindAverageByProduct(DbContext ctx)
    {
        return ctx.Database.SqlQueryRaw<Row>(
            """
            SELECT ol.[ProductId] AS [ProductId],
                   CAST(AVG(ol.[Quantity]) AS float) AS [AverageQuantity]
            FROM [{{schema}}].[ShopOrderLines] AS ol
            GROUP BY ol.[ProductId]
            """);
    }

    public sealed class Row
    {
        public int ProductId { get; set; }
        public double AverageQuantity { get; set; }
    }
}
```

FILE: FindAverageByProduct.sql | SqlQuery
```sql
SELECT ol.[ProductId] AS [ProductId],
       CAST(AVG(ol.[Quantity]) AS float) AS [AverageQuantity]
FROM [{{schema}}].[ShopOrderLines] AS ol
GROUP BY ol.[ProductId]
```

FILE: FindBulkQuantities.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindBulkQuantitiesQuery
{
    public static IQueryable FindBulkQuantities(DbContext ctx)
    {
        return ctx.Database.SqlQueryRaw<Row>(
            """
            SELECT p.[ProductId] AS [ProductId],
                   CAST((
                       SELECT SUM(ol.[Quantity])
                       FROM [{{schema}}].[ShopOrderLines] AS ol
                       WHERE ol.[ProductId] = p.[ProductId]
                         AND ol.[Quantity] > 10
                   ) AS bigint) AS [BulkQuantity]
            FROM [{{schema}}].[ShopProducts] AS p
            """);
    }

    public sealed class Row
    {
        public int ProductId { get; set; }
        public long? BulkQuantity { get; set; }
    }
}
```

FILE: FindBulkQuantities.sql | SqlQuery
```sql
SELECT p.[ProductId] AS [ProductId],
       CAST((
           SELECT SUM(ol.[Quantity])
           FROM [{{schema}}].[ShopOrderLines] AS ol
           WHERE ol.[ProductId] = p.[ProductId]
             AND ol.[Quantity] > 10
       ) AS bigint) AS [BulkQuantity]
FROM [{{schema}}].[ShopProducts] AS p
```

FILE: FindBusyProducts.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindBusyProductsQuery
{
    public static IQueryable FindBusyProducts(DbContext ctx)
    {
        return ctx.Database.SqlQueryRaw<Row>(
            """
            SELECT ol.[ProductId] AS [ProductId]
            FROM [{{schema}}].[ShopOrderLines] AS ol
            GROUP BY ol.[ProductId]
            HAVING AVG(ol.[Quantity]) > 5
            """);
    }

    public sealed class Row
    {
        public int ProductId { get; set; }
    }
}
```

FILE: FindBusyProducts.sql | SqlQuery
```sql
SELECT ol.[ProductId] AS [ProductId]
FROM [{{schema}}].[ShopOrderLines] AS ol
GROUP BY ol.[ProductId]
HAVING AVG(ol.[Quantity]) > 5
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
            SELECT c.[CustomerId] AS [CustomerId],
                   c.[Name] + N' (' + c.[Notes] + N')' AS [Label]
            FROM [{{schema}}].[ShopCustomers] AS c
            """);
    }

    public sealed class Row
    {
        public int CustomerId { get; set; }
        public string? Label { get; set; }
    }
}
```

FILE: FindCustomerLabels.sql | SqlQuery
```sql
SELECT c.[CustomerId] AS [CustomerId],
       c.[Name] + N' (' + c.[Notes] + N')' AS [Label]
FROM [{{schema}}].[ShopCustomers] AS c
```

FILE: FindDepartmentsNotUnderTools.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindDepartmentsNotUnderToolsQuery
{
    public static IQueryable FindDepartmentsNotUnderTools(DbContext ctx)
    {
        return from d in ctx.Set<ShopDepartment>()
               join p in ctx.Set<ShopDepartment>()
                   on d.ParentDepartmentId equals (int?)p.DepartmentId
               where p.Name != "Tools"
               select new
               {
                   DepartmentId = d.DepartmentId,
                   Name = d.Name
               };
    }
}
```

FILE: FindLinesAtOrAboveAverage.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindLinesAtOrAboveAverageQuery
{
    public static IQueryable FindLinesAtOrAboveAverage(DbContext ctx)
    {
        return ctx.Database.SqlQueryRaw<Row>(
            """
            SELECT ol.[LineNumber] AS [LineNumber],
                   ol.[Quantity] AS [Quantity]
            FROM [{{schema}}].[ShopOrderLines] AS ol
            WHERE ol.[Quantity] >= (
                SELECT AVG(x.[Quantity])
                FROM [{{schema}}].[ShopOrderLines] AS x
            )
            """);
    }

    public sealed class Row
    {
        public int LineNumber { get; set; }
        public int Quantity { get; set; }
    }
}
```

FILE: FindLinesAtOrAboveAverage.sql | SqlQuery
```sql
SELECT ol.[LineNumber] AS [LineNumber],
       ol.[Quantity] AS [Quantity]
FROM [{{schema}}].[ShopOrderLines] AS ol
WHERE ol.[Quantity] >= (
    SELECT AVG(x.[Quantity])
    FROM [{{schema}}].[ShopOrderLines] AS x
)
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
            SELECT d.[Name] AS [Name],
                   CAST(SUM(d.[ParentDepartmentId]) AS bigint) AS [ParentSum]
            FROM [{{schema}}].[ShopDepartments] AS d
            GROUP BY d.[Name]
            """);
    }

    public sealed class Row
    {
        public string Name { get; set; } = null!;
        public long? ParentSum { get; set; }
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

REPORT:
```json
{
  "model": "OpenAI GPT-5.2",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "NHibernate HQL implicit joins through a many-to-one association are inner joins, so the department parent queries use inner joins.",
    "NHibernate renders avg(integer) as SQL Server AVG(integer), which truncates to an integer before being returned as a double; raw SQL preserves this behavior.",
    "NHibernate sum(integer) is returned as a nullable 64-bit integer, while an empty or all-null SQL SUM is NULL; the raw SQL casts the SUM result to bigint without coalescing NULL to zero.",
    "NHibernate 5.7 on SQL Server renders HQL concat using the + operator, which returns NULL when Notes is NULL under the supplied CONCAT_NULL_YIELDS_NULL setting.",
    "SqlQueryRaw<T> can materialize the nested public projection types in the query files as unmapped EF Core query result types."
  ]
}
```