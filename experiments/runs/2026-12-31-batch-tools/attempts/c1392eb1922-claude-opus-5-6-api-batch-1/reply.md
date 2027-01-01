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
    [Unicode(false)]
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
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindDepartmentParentsQuery
{
    // The implicit join of HQL (d.Parent.Name) is an inner join: departments without a parent are left out.
    public static IQueryable FindDepartmentParents(DbContext ctx)
    {
        return ctx.Set<ShopDepartment>()
            .Join(
                ctx.Set<ShopDepartment>(),
                d => d.ParentDepartmentId,
                p => (int?)p.DepartmentId,
                (d, p) => new { DepartmentId = d.DepartmentId, ParentName = p.Name });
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
    // AVG over an INT column is an integer average in T-SQL; Average() of EF Core would cast to float first.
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
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindBulkQuantitiesQuery
{
    // The grouped subquery yields no row, hence NULL, where no line matches; a plain Sum() would yield 0.
    public static IQueryable FindBulkQuantities(DbContext ctx)
    {
        IQueryable<ShopOrderLine> lines = ctx.Set<ShopOrderLine>();

        return ctx.Set<ShopProduct>()
            .Select(p => new
            {
                ProductId = p.ProductId,
                BulkQuantity = lines
                    .Where(ol => ol.ProductId == p.ProductId && ol.Quantity > 10)
                    .GroupBy(ol => ol.ProductId)
                    .Select(g => (long?)g.Sum(ol => ol.Quantity))
                    .FirstOrDefault()
            });
    }
}
```

FILE: FindBusyProducts.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindBusyProductsQuery
{
    // Integer average, as AVG over an INT column computes it in T-SQL.
    public static IQueryable FindBusyProducts(DbContext ctx)
    {
        return ctx.Set<ShopOrderLine>()
            .GroupBy(ol => ol.ProductId)
            .Where(g => g.Sum(ol => ol.Quantity) / g.Count() > 5)
            .Select(g => new { ProductId = g.Key });
    }
}
```

FILE: FindCustomerLabels.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindCustomerLabelsQuery
{
    // concat() of the source is rendered with the + operator, so a NULL in Notes makes the whole label NULL.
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
    // The implicit join of HQL (d.Parent.Name) is an inner join: departments without a parent are left out.
    public static IQueryable FindDepartmentsNotUnderTools(DbContext ctx)
    {
        return ctx.Set<ShopDepartment>()
            .Join(
                ctx.Set<ShopDepartment>(),
                d => d.ParentDepartmentId,
                p => (int?)p.DepartmentId,
                (d, p) => new { Department = d, Parent = p })
            .Where(x => x.Parent.Name != "Tools")
            .Select(x => new { DepartmentId = x.Department.DepartmentId, Name = x.Department.Name });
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
    // The cast to int truncates the average, as AVG over an INT column does in T-SQL.
    public static IQueryable FindLinesAtOrAboveAverage(DbContext ctx)
    {
        IQueryable<ShopOrderLine> lines = ctx.Set<ShopOrderLine>();

        return ctx.Set<ShopOrderLine>()
            .Where(ol => ol.Quantity >= (int)lines.Average(x => x.Quantity))
            .Select(ol => new { LineNumber = ol.LineNumber, Quantity = ol.Quantity });
    }
}
```

FILE: FindParentSumByName.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindParentSumByNameQuery
{
    // SUM over nothing but NULLs is NULL in the source; Sum() of EF Core alone would yield 0.
    public static IQueryable FindParentSumByName(DbContext ctx)
    {
        return ctx.Set<ShopDepartment>()
            .GroupBy(d => d.Name)
            .Select(g => new
            {
                Name = g.Key,
                ParentSum = g.Count(d => d.ParentDepartmentId != null) == 0
                    ? (long?)null
                    : (long?)g.Sum(d => d.ParentDepartmentId)
            });
    }
}
```

REPORT:
```json
{
  "model": "Claude (Anthropic); the exact version is not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The code was neither compiled nor run; it rests on knowledge of NHibernate and EF Core behaviour.",
    "The source application uses one of NHibernate's SQL Server dialects without custom function registrations.",
    "The implicit association path d.Parent.Name in HQL is an inner join, both in the select list and in the where clause, so departments without a parent are not returned by FindDepartmentParents and FindDepartmentsNotUnderTools.",
    "HQL avg over an Int32 property is sent as AVG over the INT column without a cast, so SQL Server returns a truncated integer average. It is reproduced as integer SUM / COUNT in the grouped queries and as an average cast to int in FindLinesAtOrAboveAverage.",
    "NHibernate types avg as Double and sum over Int32 as Int64, so AverageQuantity is a double holding the truncated value, and BulkQuantity and ParentSum are long?.",
    "HQL sum yields NULL where no non-null value is summed. EF Core's Sum yields 0 there, so BulkQuantity and ParentSum are written so as to return NULL.",
    "HQL concat is rendered with the + operator in the SQL Server dialects, so Label is NULL where Notes is NULL.",
    "No query has an order by, so the row order is unspecified in both source and translation.",
    "The insert=false/update=false setting of ParentDepartmentId has no attribute equivalent. ParentDepartmentId is mapped as the foreign key property of the Parent navigation.",
    "Column lengths and types that the hbm.xml omits are taken from the given table definitions.",
    "Foreign keys for which the source has no association are not modelled as navigations.",
    "Each query class is named after its query with the suffix Query, because a C# method cannot carry the name of its enclosing class. The methods keep the query names."
  ]
}
```