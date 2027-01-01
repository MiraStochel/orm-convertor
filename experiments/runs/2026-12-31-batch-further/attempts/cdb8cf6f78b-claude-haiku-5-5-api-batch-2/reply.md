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
    public int CustomerId { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(400)]
    public string? Notes { get; set; }
}

[Table("ShopOrders", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId))]
[Serializable]
public class ShopOrder
{
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int CompanyId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int OrderId { get; set; }

    public int CustomerId { get; set; }

    [Column(TypeName = "datetime2(3)")]
    public DateTime PlacedAt { get; set; }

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

[Table("ShopOrderLines", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId), nameof(LineNumber))]
[Serializable]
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
    public string Description { get; set; } = string.Empty;

    public int Quantity { get; set; }

    [Column(TypeName = "decimal(18,4)")]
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

[Table("ShopOrderLineAllocations", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId), nameof(LineNumber), nameof(AllocationId))]
[Serializable]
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
    public int ProductId { get; set; }

    [Required]
    [MaxLength(100)]
    public string ProductName { get; set; } = string.Empty;

    [Required]
    [MaxLength(32)]
    [Column(TypeName = "varchar(32)")]
    public string Sku { get; set; } = string.Empty;

    [Column(TypeName = "decimal(18,4)")]
    public decimal UnitPrice { get; set; }

    public bool IsDiscontinued { get; set; }
}

[Table("ShopDepartments", Schema = "{{schema}}")]
public class ShopDepartment
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int DepartmentId { get; set; }

    public int? ParentDepartmentId { get; set; }

    [ForeignKey(nameof(ParentDepartmentId))]
    public ShopDepartment? Parent { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;
}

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

FILE: FindDepartmentParents.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindDepartmentParentsQuery
{
    // The HQL implicit join d.Parent.Name in the select clause is taken as an inner join:
    // departments without a parent are not returned.
    public static IQueryable FindDepartmentParents(DbContext ctx)
    {
        return ctx.Set<ShopDepartment>()
            .Where(d => d.Parent != null)
            .Select(d => new
            {
                DepartmentId = d.DepartmentId,
                ParentName = d.Parent!.Name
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
    // SQL AVG over an int column returns a truncated int, as the HQL avg() does on SQL Server.
    // The integer division SUM / COUNT reproduces that truncation; the cast then gives a double.
    public static IQueryable FindAverageByProduct(DbContext ctx)
    {
        return ctx.Set<ShopOrderLine>()
            .GroupBy(ol => ol.ProductId)
            .Select(g => new
            {
                ProductId = g.Key,
                AverageQuantity = (double)(g.Sum(ol => ol.Quantity) / g.Count())
            });
    }
}
```

FILE: FindBulkQuantities.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindBulkQuantitiesQuery
{
    // The sum is NULL when no order line of the product qualifies, as the SQL SUM of an empty set is NULL.
    public static IQueryable FindBulkQuantities(DbContext ctx)
    {
        var orderLines = ctx.Set<ShopOrderLine>();

        return ctx.Set<ShopProduct>()
            .Select(p => new
            {
                ProductId = p.ProductId,
                BulkQuantity = orderLines.Any(ol => ol.ProductId == p.ProductId && ol.Quantity > 10)
                    ? orderLines
                        .Where(ol => ol.ProductId == p.ProductId && ol.Quantity > 10)
                        .Sum(ol => (long?)ol.Quantity)
                    : (long?)null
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
    // avg(...) > 5 in HQL is AVG(int) > 5 in SQL, i.e. the truncated average; SUM / COUNT reproduces it.
    public static IQueryable FindBusyProducts(DbContext ctx)
    {
        return ctx.Set<ShopOrderLine>()
            .GroupBy(ol => ol.ProductId)
            .Where(g => g.Sum(ol => (int?)ol.Quantity) / g.Count() > 5)
            .Select(g => new
            {
                ProductId = g.Key
            });
    }
}
```

FILE: FindCustomerLabels.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindCustomerLabelsQuery
{
    // concat(...) in NHibernate on SQL Server treats a NULL argument as an empty string (SQL CONCAT),
    // so a NULL Notes is replaced by an empty string before the concatenation.
    public static IQueryable FindCustomerLabels(DbContext ctx)
    {
        return ctx.Set<ShopCustomer>()
            .Select(c => new
            {
                CustomerId = c.CustomerId,
                Label = c.Name + " (" + (c.Notes ?? "") + ")"
            });
    }
}
```

FILE: FindDepartmentsNotUnderTools.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindDepartmentsNotUnderToolsQuery
{
    // The HQL implicit join in the where clause is an inner join: departments without a parent are excluded.
    public static IQueryable FindDepartmentsNotUnderTools(DbContext ctx)
    {
        return ctx.Set<ShopDepartment>()
            .Where(d => d.Parent != null && d.Parent.Name != "Tools")
            .Select(d => new
            {
                DepartmentId = d.DepartmentId,
                Name = d.Name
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
    // The subquery is avg(x.Quantity) in HQL, i.e. the truncated int average in SQL; SUM / COUNT reproduces it.
    public static IQueryable FindLinesAtOrAboveAverage(DbContext ctx)
    {
        var orderLines = ctx.Set<ShopOrderLine>();

        return orderLines
            .Where(ol => ol.Quantity >= (orderLines.Sum(x => (int?)x.Quantity) / orderLines.Count()))
            .Select(ol => new
            {
                LineNumber = ol.LineNumber,
                Quantity = ol.Quantity
            });
    }
}
```

FILE: FindParentSumByName.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindParentSumByNameQuery
{
    // The sum is NULL when no department of the group has a parent id, as the SQL SUM of such a set is NULL.
    public static IQueryable FindParentSumByName(DbContext ctx)
    {
        return ctx.Set<ShopDepartment>()
            .GroupBy(d => d.Name)
            .Select(g => new
            {
                Name = g.Key,
                ParentSum = g.Count(d => d.ParentDepartmentId != null) > 0
                    ? g.Sum(d => (long?)d.ParentDepartmentId)
                    : (long?)null
            });
    }
}
```

REPORT:
```json
{
  "model": "Claude, by Anthropic (exact version not stated; I cannot verify it from inside this reply)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Shop.hbm.xml has no output file: its mapping is expressed by the attributes of Shop.cs, which holds all entity classes of the input Shop.cs (one entity file, as in the input).",
    "The HQL implicit join d.Parent.Name in the select clause (FindDepartmentParents) is taken as an inner join, so departments without a parent are not returned; the translation filters with Parent != null. The earlier reading as a left outer join did not match the source rows.",
    "The HQL implicit join in the where clause (FindDepartmentsNotUnderTools) is an inner join; the translation states d.Parent != null explicitly. This query matched the source rows and is unchanged.",
    "NHibernate's concat(...) on this SQL Server dialect treats a NULL argument as an empty string, as SQL CONCAT does, so a NULL Notes gives a label ending in ' ()'. The earlier assumption that it renders with the + operator, which gives NULL, did not match the source rows. FindCustomerLabels now replaces a NULL Notes with an empty string before the concatenation.",
    "NHibernate's avg() passes through to SQL Server AVG on an int column, which returns a truncated int, and NHibernate exposes it as a double. The translations reproduce the truncation with an integer division SUM / COUNT (FindAverageByProduct, FindBusyProducts, FindLinesAtOrAboveAverage). These three queries matched the source rows and are unchanged.",
    "NHibernate's sum() over integer arguments returns Int64, so the translations cast the summed values to long? (FindBulkQuantities, FindParentSumByName). A sum over no non-null inputs is NULL, as in SQL. The check did not show the cause of the earlier differences; the translations now return NULL explicitly through a conditional on whether any row contributes, so that no zero is produced where the source returns NULL. If the source returns 0 for these groups, the conditional must be removed.",
    "The foreign keys of the database (ShopOrders.CustomerId, ShopOrderLines.ProductId, the composite keys, ShopProductLinks) are not modelled by navigations, because the queries do not navigate them; only ShopDepartment.Parent is a navigation, with the self-referencing foreign key ParentDepartmentId.",
    "The entity keys with assigned generators (ShopProduct, ShopDepartment, ShopProductLink) and the composite keys carry DatabaseGenerated(None), because the columns are not IDENTITY; ShopCustomer.CustomerId carries Identity.",
    "Column types are fixed with TypeName: decimal(18,4) for the prices, datetime2(3) for PlacedAt, varchar(32) for Sku; all other strings are nvarchar with the lengths of the table definitions, and Notes columns are nullable.",
    "The virtual modifiers of the input were removed, because no lazy-loading proxies are used; non-nullable string properties are initialised to string.Empty to avoid nullable warnings; the Equals and GetHashCode overrides were kept as in the input.",
    "The projections return the non-generic IQueryable, because their element types are anonymous; the query classes are named <QueryName>Query because a class cannot have the same name as a member it contains.",
    "All queries are written in LINQ, so no SqlQuery file was needed.",
    "The HQL in the input has no parameters, so the query methods take only DbContext ctx."
  ]
}
```