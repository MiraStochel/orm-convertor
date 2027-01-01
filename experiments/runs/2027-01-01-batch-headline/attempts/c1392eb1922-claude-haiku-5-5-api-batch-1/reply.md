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

[Serializable]
[Table("ShopOrders", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId))]
public class ShopOrder
{
    [Column("CompanyId")]
    public int CompanyId { get; set; }

    [Column("OrderId")]
    public int OrderId { get; set; }

    [Column("CustomerId")]
    public int CustomerId { get; set; }

    [Column("PlacedAt", TypeName = "datetime2(3)")]
    public DateTime PlacedAt { get; set; }

    [Column("IsCancelled")]
    public bool IsCancelled { get; set; }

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
    public ShopDepartment? Parent { get; set; }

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

FILE: ShopQueryRows.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[NotMapped]
public class AverageByProductRow
{
    public int ProductId { get; set; }
    public double AverageQuantity { get; set; }
}

[NotMapped]
public class BusyProductRow
{
    public int ProductId { get; set; }
}

[NotMapped]
public class CustomerLabelRow
{
    public int CustomerId { get; set; }
    public string? Label { get; set; }
}

[NotMapped]
public class LineAtOrAboveAverageRow
{
    public int LineNumber { get; set; }
    public int Quantity { get; set; }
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
        IQueryable<ShopDepartment> departments = ctx.Set<ShopDepartment>();

        return departments.Select(d => new
        {
            DepartmentId = d.DepartmentId,
            ParentName = d.Parent!.Name,
        });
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
        return ctx.Database.SqlQueryRaw<AverageByProductRow>("""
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
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindBulkQuantitiesQuery
{
    public static IQueryable FindBulkQuantities(DbContext ctx)
    {
        IQueryable<ShopProduct> products = ctx.Set<ShopProduct>();
        IQueryable<ShopOrderLine> lines = ctx.Set<ShopOrderLine>();

        return products.Select(p => new
        {
            ProductId = p.ProductId,
            BulkQuantity = lines
                .Where(ol => ol.ProductId == p.ProductId && ol.Quantity > 10)
                .Sum(ol => (long?)ol.Quantity),
        });
    }
}
```

FILE: FindBusyProducts.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindBusyProductsQuery
{
    public static IQueryable FindBusyProducts(DbContext ctx)
    {
        return ctx.Database.SqlQueryRaw<BusyProductRow>("""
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
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindCustomerLabelsQuery
{
    public static IQueryable FindCustomerLabels(DbContext ctx)
    {
        return ctx.Database.SqlQueryRaw<CustomerLabelRow>("""
            SELECT c.[CustomerId] AS [CustomerId],
                   (c.[Name] + N' (' + c.[Notes] + N')') AS [Label]
            FROM [{{schema}}].[ShopCustomers] AS c
            """);
    }
}
```

FILE: FindCustomerLabels.sql | SqlQuery
```sql
SELECT c.[CustomerId] AS [CustomerId],
       (c.[Name] + N' (' + c.[Notes] + N')') AS [Label]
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
        IQueryable<ShopDepartment> departments = ctx.Set<ShopDepartment>();

        return departments
            .Where(d => d.Parent != null && d.Parent.Name != "Tools")
            .Select(d => new
            {
                DepartmentId = d.DepartmentId,
                Name = d.Name,
            });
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
        return ctx.Database.SqlQueryRaw<LineAtOrAboveAverageRow>("""
            SELECT ol.[LineNumber] AS [LineNumber],
                   ol.[Quantity] AS [Quantity]
            FROM [{{schema}}].[ShopOrderLines] AS ol
            WHERE ol.[Quantity] >= (SELECT AVG(x.[Quantity]) FROM [{{schema}}].[ShopOrderLines] AS x)
            """);
    }
}
```

FILE: FindLinesAtOrAboveAverage.sql | SqlQuery
```sql
SELECT ol.[LineNumber] AS [LineNumber],
       ol.[Quantity] AS [Quantity]
FROM [{{schema}}].[ShopOrderLines] AS ol
WHERE ol.[Quantity] >= (SELECT AVG(x.[Quantity]) FROM [{{schema}}].[ShopOrderLines] AS x)
```

FILE: FindParentSumByName.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindParentSumByNameQuery
{
    public static IQueryable FindParentSumByName(DbContext ctx)
    {
        IQueryable<ShopDepartment> departments = ctx.Set<ShopDepartment>();

        return departments
            .GroupBy(d => d.Name)
            .Select(g => new
            {
                Name = g.Key,
                ParentSum = g.Sum(d => (long?)d.ParentDepartmentId),
            });
    }
}
```

REPORT:
```json
{
  "model": "Claude (Anthropic); the exact version is not stated by the model",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The select-clause implicit join d.Parent.Name in FindDepartmentParents is a left outer join in NHibernate, so root departments appear with ParentName null. The where-clause implicit join in FindDepartmentsNotUnderTools is an inner join, so root departments are excluded there; the LINQ uses Parent != null to force the same result.",
    "NHibernate's avg returns Double, but SQL Server computes AVG over an int column as int, which truncates. The queries that depend on avg (FindAverageByProduct, FindBusyProducts, FindLinesAtOrAboveAverage) are therefore written as SQL, so the truncation is reproduced. FindAverageByProduct casts the result to float, matching the Double type read by NHibernate.",
    "NHibernate's sum over an int returns Int64, so ParentSum and BulkQuantity are long? and are null when no row matches, as in NHibernate.",
    "The HQL concat is translated by the NHibernate MsSql dialect to the + operator, so with CONCAT_NULL_YIELDS_NULL on, Label is null when Notes is null.",
    "The SQL-backed queries use SqlQueryRaw<T> with [NotMapped] result classes in ShopQueryRows.cs. These classes are unmapped, so the caller does not register them as entity types. The SQL text appears both in the .cs file and in the matching .sql file.",
    "Projection queries return the non-generic IQueryable, as the caller's specification says for projections. The class around each method is named <QueryName>Query, because a member cannot share the name of its enclosing type.",
    "Composite keys use [PrimaryKey] and are not identity columns, which matches the schema. The single-column keys of ShopProduct, ShopDepartment and ShopProductLink are marked DatabaseGenerated None, because their NHibernate generator is assigned. ShopCustomer's key is identity.",
    "Column types are set explicitly where EF Core's defaults differ from the schema: datetime2(3) for PlacedAt, decimal(18,4) for UnitPrice, and varchar(32) for Sku.",
    "The input has no navigation from ShopOrder or ShopOrderLine to their related tables, and none was added. ShopDepartment.Parent is mapped as a self-reference through ParentDepartmentId with ForeignKey. The NHibernate insert=false and update=false flags do not affect queries and were not carried over.",
    "The virtual modifiers were removed, because no lazy-loading proxies are used. The Equals and GetHashCode overrides and the Serializable attributes are kept unchanged.",
    "Every table uses the schema placeholder {{schema}} in its Table attribute and in every SQL text."
  ]
}
```