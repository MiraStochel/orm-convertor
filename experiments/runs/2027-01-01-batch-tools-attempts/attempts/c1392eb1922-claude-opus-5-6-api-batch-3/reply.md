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
    public virtual int CustomerId { get; set; }

    [Required]
    [MaxLength(100)]
    [Column("Name")]
    public virtual string Name { get; set; } = null!;

    [MaxLength(400)]
    [Column("Notes")]
    public virtual string? Notes { get; set; }
}
```

FILE: ShopOrder.cs | CSharpEntity
```csharp
using System;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop;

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
```

FILE: ShopOrderLine.cs | CSharpEntity
```csharp
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop;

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
```

FILE: ShopOrderLineAllocation.cs | CSharpEntity
```csharp
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop;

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
    // The implicit join d.Parent.Name of HQL is an inner join: departments without a parent are not returned.
    public static IQueryable FindDepartmentParents(DbContext ctx)
    {
        return from d in ctx.Set<ShopDepartment>()
               join p in ctx.Set<ShopDepartment>() on d.ParentDepartmentId equals (int?)p.DepartmentId
               select new { DepartmentId = d.DepartmentId, ParentName = p.Name };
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
    // avg over an INT column is an integer average in T-SQL (truncated); NHibernate returns it as a double.
    public static IQueryable FindAverageByProduct(DbContext ctx)
    {
        return ctx.Set<ShopOrderLine>()
            .GroupBy(ol => ol.ProductId)
            .Select(g => new
            {
                ProductId = g.Key,
                AverageQuantity = (double)(g.Sum(x => (long)x.Quantity) / g.LongCount())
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
    // sum over no rows is NULL in SQL, whereas Sum of EF Core yields 0: the NULL is restored explicitly.
    public static IQueryable FindBulkQuantities(DbContext ctx)
    {
        IQueryable<ShopOrderLine> lines = ctx.Set<ShopOrderLine>();

        return ctx.Set<ShopProduct>()
            .Select(p => new
            {
                ProductId = p.ProductId,
                BulkQuantity = lines.Any(ol => ol.ProductId == p.ProductId && ol.Quantity > 10)
                    ? (long?)lines
                        .Where(ol => ol.ProductId == p.ProductId && ol.Quantity > 10)
                        .Sum(ol => (long)ol.Quantity)
                    : null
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
    // avg over an INT column is an integer average in T-SQL: 5.5 becomes 5 and is not greater than 5.
    public static IQueryable FindBusyProducts(DbContext ctx)
    {
        return ctx.Set<ShopOrderLine>()
            .GroupBy(ol => ol.ProductId)
            .Where(g => g.Sum(x => (long)x.Quantity) / g.LongCount() > 5)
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
    // NHibernate renders concat with the operator + on SQL Server: NULL notes make the whole label NULL.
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
    // The implicit join d.Parent.Name of HQL is an inner join: departments without a parent are not returned.
    public static IQueryable FindDepartmentsNotUnderTools(DbContext ctx)
    {
        return from d in ctx.Set<ShopDepartment>()
               join p in ctx.Set<ShopDepartment>() on d.ParentDepartmentId equals (int?)p.DepartmentId
               where p.Name != "Tools"
               select new { DepartmentId = d.DepartmentId, Name = d.Name };
    }
}
```

FILE: FindLinesAtOrAboveAverage.cs | CSharpQuery
```csharp
using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindLinesAtOrAboveAverageQuery
{
    // avg over an INT column is an integer average in T-SQL: the average is truncated before the comparison.
    public static IQueryable FindLinesAtOrAboveAverage(DbContext ctx)
    {
        IQueryable<ShopOrderLine> lines = ctx.Set<ShopOrderLine>();

        return ctx.Set<ShopOrderLine>()
            .Where(ol => ol.Quantity >= Math.Truncate(lines.Average(x => x.Quantity)))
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
    // sum over NULLs alone is NULL in SQL, whereas Sum of EF Core yields 0: the NULL is restored explicitly.
    public static IQueryable FindParentSumByName(DbContext ctx)
    {
        return ctx.Set<ShopDepartment>()
            .GroupBy(d => d.Name)
            .Select(g => new
            {
                Name = g.Key,
                ParentSum = g.Count(x => x.ParentDepartmentId != null) > 0
                    ? g.Sum(x => (long?)x.ParentDepartmentId)
                    : null
            });
    }
}
```

REPORT:
```json
{
  "model": "Claude, by Anthropic (exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Nothing was compiled or run; the translation rests on knowledge of NHibernate 5.7 and EF Core 10 behaviour.",
    "The implicit association path d.Parent.Name in HQL is an inner join in NHibernate, in the select list as well as in the where clause, so departments without a parent are excluded from FindDepartmentParents and FindDepartmentsNotUnderTools.",
    "NHibernate passes HQL avg over an Int32 property to SQL Server as avg(column) without a cast, so the average is the truncated integer average, and returns it as a Double. The translation truncates in FindAverageByProduct, FindBusyProducts and FindLinesAtOrAboveAverage, and AverageQuantity is a double.",
    "NHibernate returns sum over an Int32 property as Int64, and NULL where there is no non-null value. BulkQuantity and ParentSum are therefore long?, with the NULL restored explicitly because EF Core's Sum yields 0.",
    "The SQL Server dialect of NHibernate renders concat(...) with the + operator, so Label is NULL where Notes is NULL.",
    "Sums are computed as bigint; they differ from the source only where the int sum of the source would overflow and raise an error.",
    "No source query has an order by, so the order of the rows is taken as unspecified.",
    "ParentDepartmentId was read-only in the NHibernate mapping (insert=false, update=false) and the column was written through Parent. In EF Core the property is the foreign key of Parent and is writable; this does not affect the queries.",
    "Column lengths and types (MaxLength, varchar(32), decimal(18,4), datetime2(3)) were taken from the given table definitions.",
    "Foreign keys for which the source classes have no navigation property were not added to the model.",
    "Non-nullable string properties are initialised with null! to satisfy nullable reference types.",
    "Each query method has the name of its source file; its enclosing static class has the suffix Query because a C# member cannot have the name of its enclosing type."
  ]
}
```