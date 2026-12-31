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
    public virtual int CustomerId { get; set; }

    [Required, MaxLength(100)]
    public virtual string Name { get; set; } = null!;

    [MaxLength(400)]
    public virtual string? Notes { get; set; }
}

[Serializable]
[Table("ShopOrders", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId))]
public class ShopOrder
{
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public virtual int CompanyId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public virtual int OrderId { get; set; }

    public virtual int CustomerId { get; set; }

    [Column(TypeName = "datetime2(3)")]
    public virtual DateTime PlacedAt { get; set; }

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
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public virtual int CompanyId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public virtual int OrderId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public virtual int LineNumber { get; set; }

    public virtual int ProductId { get; set; }

    [Required, MaxLength(200)]
    public virtual string Description { get; set; } = null!;

    public virtual int Quantity { get; set; }

    [Column(TypeName = "decimal(18,4)")]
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
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public virtual int CompanyId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public virtual int OrderId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public virtual int LineNumber { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public virtual int AllocationId { get; set; }

    public virtual int AllocatedQuantity { get; set; }

    [MaxLength(400)]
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
    public virtual int ProductId { get; set; }

    [Required, MaxLength(100)]
    public virtual string ProductName { get; set; } = null!;

    [Required, MaxLength(32)]
    [Column(TypeName = "varchar(32)")]
    public virtual string Sku { get; set; } = null!;

    [Column(TypeName = "decimal(18,4)")]
    public virtual decimal UnitPrice { get; set; }

    public virtual bool IsDiscontinued { get; set; }
}

[Table("ShopDepartments", Schema = "{{schema}}")]
public class ShopDepartment
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public virtual int DepartmentId { get; set; }

    public virtual int? ParentDepartmentId { get; set; }

    [ForeignKey(nameof(ParentDepartmentId))]
    public virtual ShopDepartment? Parent { get; set; }

    [Required, MaxLength(100)]
    public virtual string Name { get; set; } = null!;
}

[Table("ShopProductLinks", Schema = "{{schema}}")]
public class ShopProductLink
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public virtual int LinkId { get; set; }

    public virtual int FromProductId { get; set; }
    public virtual int ToProductId { get; set; }
}
```
FILE: FindDepartmentParents.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindDepartmentParentsQuery
{
    public static IQueryable FindDepartmentParents(DbContext ctx)
    {
        return from d in ctx.Set<ShopDepartment>()
               join parent in ctx.Set<ShopDepartment>()
                   on d.ParentDepartmentId equals (int?)parent.DepartmentId
               select new
               {
                   DepartmentId = d.DepartmentId,
                   ParentName = parent.Name
               };
    }
}
```
FILE: FindAverageByProduct.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindAverageByProductQuery
{
    public sealed class Result
    {
        public int ProductId { get; set; }
        public double AverageQuantity { get; set; }
    }

    public static IQueryable FindAverageByProduct(DbContext ctx)
    {
        return ctx.Database.SqlQueryRaw<Result>(
            """
            SELECT ol.[ProductId] AS [ProductId],
                   CAST(AVG(ol.[Quantity]) AS float) AS [AverageQuantity]
            FROM [{{schema}}].[ShopOrderLines] AS ol
            GROUP BY ol.[ProductId]
            """);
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
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindBulkQuantitiesQuery
{
    public sealed class Result
    {
        public int ProductId { get; set; }
        public long? BulkQuantity { get; set; }
    }

    public static IQueryable FindBulkQuantities(DbContext ctx)
    {
        return ctx.Database.SqlQueryRaw<Result>(
            """
            SELECT p.[ProductId] AS [ProductId],
                   (SELECT CAST(SUM(ol.[Quantity]) AS bigint)
                    FROM [{{schema}}].[ShopOrderLines] AS ol
                    WHERE ol.[ProductId] = p.[ProductId]
                      AND ol.[Quantity] > 10) AS [BulkQuantity]
            FROM [{{schema}}].[ShopProducts] AS p
            """);
    }
}
```
FILE: FindBulkQuantities.sql | SqlQuery
```sql
SELECT p.[ProductId] AS [ProductId],
       (SELECT CAST(SUM(ol.[Quantity]) AS bigint)
        FROM [{{schema}}].[ShopOrderLines] AS ol
        WHERE ol.[ProductId] = p.[ProductId]
          AND ol.[Quantity] > 10) AS [BulkQuantity]
FROM [{{schema}}].[ShopProducts] AS p
```
FILE: FindBusyProducts.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindBusyProductsQuery
{
    public sealed class Result
    {
        public int ProductId { get; set; }
    }

    public static IQueryable FindBusyProducts(DbContext ctx)
    {
        return ctx.Database.SqlQueryRaw<Result>(
            """
            SELECT ol.[ProductId] AS [ProductId]
            FROM [{{schema}}].[ShopOrderLines] AS ol
            GROUP BY ol.[ProductId]
            HAVING AVG(ol.[Quantity]) > 5
            """);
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
using System.Linq;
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
                Label = c.Notes == null ? null : c.Name + " (" + c.Notes + ")"
            });
    }
}
```
FILE: FindDepartmentsNotUnderTools.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindDepartmentsNotUnderToolsQuery
{
    public static IQueryable FindDepartmentsNotUnderTools(DbContext ctx)
    {
        return from d in ctx.Set<ShopDepartment>()
               join parent in ctx.Set<ShopDepartment>()
                   on d.ParentDepartmentId equals (int?)parent.DepartmentId
               where parent.Name != "Tools"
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
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindLinesAtOrAboveAverageQuery
{
    public sealed class Result
    {
        public int LineNumber { get; set; }
        public int Quantity { get; set; }
    }

    public static IQueryable FindLinesAtOrAboveAverage(DbContext ctx)
    {
        return ctx.Database.SqlQueryRaw<Result>(
            """
            SELECT ol.[LineNumber] AS [LineNumber],
                   ol.[Quantity] AS [Quantity]
            FROM [{{schema}}].[ShopOrderLines] AS ol
            WHERE ol.[Quantity] >=
                  (SELECT AVG(x.[Quantity])
                   FROM [{{schema}}].[ShopOrderLines] AS x)
            """);
    }
}
```
FILE: FindLinesAtOrAboveAverage.sql | SqlQuery
```sql
SELECT ol.[LineNumber] AS [LineNumber],
       ol.[Quantity] AS [Quantity]
FROM [{{schema}}].[ShopOrderLines] AS ol
WHERE ol.[Quantity] >=
      (SELECT AVG(x.[Quantity])
       FROM [{{schema}}].[ShopOrderLines] AS x)
```
FILE: FindParentSumByName.cs | CSharpQuery
```csharp
using System.Linq;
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
REPORT:
```json
{
  "model": "GPT-6 (Codex)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied Codex developer instructions, a skills catalog, tool descriptions, sandbox permissions, previously approved command prefixes, and workspace metadata including the working directory, shell, date and time zone. I ignored these as sources for the translation."
  ],
  "assumptions": [
    "The source uses the standard NHibernate SQL Server dialect with no custom HQL function registrations. I assumed it emits AVG(Quantity) over SQL Server int values, so SQL Server truncates fractional averages toward zero before NHibernate materializes a double. This affects all three average queries.",
    "I assumed HQL sum over Int32 returns a nullable Int64 result and SQL Server evaluates SUM on the original int column. The outer casts preserve SQL Server's int overflow behavior and null results for empty or all-null inputs.",
    "I assumed the dialect renders HQL concat with the SQL Server + operator, so a null Notes value produces a null Label.",
    "I treated both implicit paths through d.Parent.Name as inner joins, excluding departments without a parent.",
    "I incorporated Shop.hbm.xml into Shop.cs. ParentDepartmentId is the single mapped foreign key shared with Parent. EF Core permits direct changes to that scalar, whereas the NHibernate mapping delegates writes to Parent. The requested queries only read it.",
    "I used Database.SqlQueryRaw for projections requiring SQL Server aggregate semantics and ctx.Set<TEntity>() for the LINQ queries. The raw SQL result classes are nested in the query files.",
    "I did not compile or execute the translation, as requested."
  ]
}
```