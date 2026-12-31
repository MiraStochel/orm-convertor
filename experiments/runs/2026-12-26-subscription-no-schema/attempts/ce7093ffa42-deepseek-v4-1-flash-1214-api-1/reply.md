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
    [Column("Name", TypeName = "nvarchar(255)")]
    public virtual string Name { get; set; } = null!;

    [Column("Notes", TypeName = "nvarchar(255)")]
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

    [Column("PlacedAt", TypeName = "datetime")]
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
    [Column("Description", TypeName = "nvarchar(255)")]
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

    [Column("Notes", TypeName = "nvarchar(255)")]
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
    [Column("ProductName", TypeName = "nvarchar(255)")]
    public virtual string ProductName { get; set; } = null!;

    [Required]
    [Column("Sku", TypeName = "varchar(255)")]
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
    [Column("Name", TypeName = "nvarchar(255)")]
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
    public static IQueryable FindDepartmentParents(DbContext ctx)
    {
        return
            from d in ctx.Set<ShopDepartment>()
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
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindAverageByProductQuery
{
    public static IQueryable FindAverageByProduct(DbContext ctx)
    {
        return
            from ol in ctx.Set<ShopOrderLine>()
            group ol by ol.ProductId into g
            select new
            {
                ProductId = g.Key,
                AverageQuantity = (double)(g.Sum(x => x.Quantity) / g.Count())
            };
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
    public static IQueryable FindBulkQuantities(DbContext ctx)
    {
        return
            from p in ctx.Set<ShopProduct>()
            select new
            {
                ProductId = p.ProductId,
                BulkQuantity =
                    ctx.Set<ShopOrderLine>()
                        .Any(ol => ol.ProductId == p.ProductId && ol.Quantity > 10)
                        ? (long?)ctx.Set<ShopOrderLine>()
                            .Where(ol => ol.ProductId == p.ProductId && ol.Quantity > 10)
                            .Sum(ol => (int?)ol.Quantity)
                        : null
            };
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
    public static IQueryable FindBusyProducts(DbContext ctx)
    {
        return
            from ol in ctx.Set<ShopOrderLine>()
            group ol by ol.ProductId into g
            where g.Sum(x => x.Quantity) / g.Count() > 5
            select new
            {
                ProductId = g.Key
            };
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
    public static IQueryable FindCustomerLabels(DbContext ctx)
    {
        return
            from c in ctx.Set<ShopCustomer>()
            select new
            {
                CustomerId = c.CustomerId,
                Label = c.Notes == null
                    ? null
                    : c.Name + " (" + c.Notes! + ")"
            };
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
        return
            from d in ctx.Set<ShopDepartment>()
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
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindLinesAtOrAboveAverageQuery
{
    public static IQueryable FindLinesAtOrAboveAverage(DbContext ctx)
    {
        return ctx.Set<ShopOrderLine>()
            .FromSqlRaw("SELECT * FROM {{schema}}.ShopOrderLines WHERE Quantity >= (SELECT AVG(Quantity) FROM {{schema}}.ShopOrderLines)")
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
using System.Linq;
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
                ParentSum = g.Max(x => x.ParentDepartmentId) == null
                    ? null
                    : (long?)g.Sum(x => (int?)x.ParentDepartmentId)
            };
    }
}
```

FILE: FindLinesAtOrAboveAverage.sql | SqlQuery
```sql
SELECT * FROM {{schema}}.ShopOrderLines WHERE Quantity >= (SELECT AVG(Quantity) FROM {{schema}}.ShopOrderLines)
```

REPORT:
```json
{
  "model": "OpenAI GPT-5",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "HQL implicit navigation joins such as d.Parent.Name are inner joins.",
    "NHibernate 5.7 maps HQL concat on SQL Server using +, so a null Notes value makes the whole concatenation null.",
    "NHibernate/SQL Server AVG over an integer quantity truncates to an integer before NHibernate exposes it as a double; integer SUM/COUNT division was used to preserve that behavior.",
    "HQL sum over an integral property has Int64 result type and returns null when there is no non-null input.",
    "Unspecified NHibernate string lengths were mapped as 255, String as nvarchar(255), AnsiString as varchar(255), and DateTime as datetime.",
    "The duplicate ParentDepartmentId mapping and Parent many-to-one were represented as one EF Core foreign-key scalar plus navigation mapped to the same column."
  ]
}
```