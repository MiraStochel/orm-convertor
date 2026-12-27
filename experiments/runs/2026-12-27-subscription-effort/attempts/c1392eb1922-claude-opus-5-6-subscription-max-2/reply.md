FILE: Shop.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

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
    [MaxLength(100)]
    public string Name { get; set; } = null!;

    [Column("Notes")]
    [MaxLength(400)]
    public string? Notes { get; set; }
}

[Table("ShopOrders", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId))]
public class ShopOrder
{
    [Column("CompanyId")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int CompanyId { get; set; }

    [Column("OrderId")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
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

[Table("ShopOrderLines", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId), nameof(LineNumber))]
public class ShopOrderLine
{
    [Column("CompanyId")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int CompanyId { get; set; }

    [Column("OrderId")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int OrderId { get; set; }

    [Column("LineNumber")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int LineNumber { get; set; }

    [Column("ProductId")]
    public int ProductId { get; set; }

    [Required]
    [Column("Description")]
    [MaxLength(200)]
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

[Table("ShopOrderLineAllocations", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId), nameof(LineNumber), nameof(AllocationId))]
public class ShopOrderLineAllocation
{
    [Column("CompanyId")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int CompanyId { get; set; }

    [Column("OrderId")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int OrderId { get; set; }

    [Column("LineNumber")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int LineNumber { get; set; }

    [Column("AllocationId")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int AllocationId { get; set; }

    [Column("AllocatedQuantity")]
    public int AllocatedQuantity { get; set; }

    [Column("Notes")]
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
    [Column("ProductId")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int ProductId { get; set; }

    [Required]
    [Column("ProductName")]
    [MaxLength(100)]
    public string ProductName { get; set; } = null!;

    [Required]
    [Column("Sku", TypeName = "varchar(32)")]
    [MaxLength(32)]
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
    [Column("DepartmentId")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int DepartmentId { get; set; }

    [Column("ParentDepartmentId")]
    public int? ParentDepartmentId { get; set; }

    [ForeignKey(nameof(ParentDepartmentId))]
    public ShopDepartment? Parent { get; set; }

    [Required]
    [Column("Name")]
    [MaxLength(100)]
    public string Name { get; set; } = null!;
}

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

FILE: FindDepartmentParents.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindDepartmentParentsQuery
{
    public static IQueryable FindDepartmentParents(DbContext ctx)
    {
        // The HQL path d.Parent.Name is an inner join: departments without a parent are left out.
        return from d in ctx.Set<ShopDepartment>()
               join parent in ctx.Set<ShopDepartment>()
                   on d.ParentDepartmentId equals (int?)parent.DepartmentId
               select new
               {
                   d.DepartmentId,
                   ParentName = parent.Name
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
        // AVG over an INT column is an integer in T-SQL. EF Core averages as float,
        // so the cast to int cuts off the fraction in the same way.
        return ctx.Set<ShopOrderLine>()
            .GroupBy(ol => ol.ProductId)
            .Select(g => new
            {
                ProductId = g.Key,
                AverageQuantity = (double)(int)g.Average(ol => ol.Quantity)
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
    public static IQueryable FindBulkQuantities(DbContext ctx)
    {
        IQueryable<ShopOrderLine> bulkLines = ctx.Set<ShopOrderLine>().Where(ol => ol.Quantity > 10);

        // SUM over no row is NULL in the source query, while Sum in EF Core gives 0.
        return ctx.Set<ShopProduct>()
            .Select(p => new
            {
                p.ProductId,
                BulkQuantity = bulkLines.Any(ol => ol.ProductId == p.ProductId)
                    ? (long?)bulkLines.Where(ol => ol.ProductId == p.ProductId).Sum(ol => ol.Quantity)
                    : null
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
        // AVG over an INT column is an integer in T-SQL: an average of 5.5 counts as 5 and is not above 5.
        return ctx.Set<ShopOrderLine>()
            .GroupBy(ol => ol.ProductId)
            .Where(g => (int)g.Average(ol => ol.Quantity) > 5)
            .Select(g => new { ProductId = g.Key });
    }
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
        // HQL concat is the + operator of T-SQL: a NULL in Notes makes the whole label NULL.
        return ctx.Set<ShopCustomer>()
            .Select(c => new
            {
                c.CustomerId,
                Label = c.Notes == null ? null : c.Name + " (" + c.Notes + ")"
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
    public static IQueryable FindDepartmentsNotUnderTools(DbContext ctx)
    {
        // The HQL path d.Parent.Name is an inner join: departments without a parent are left out.
        return from d in ctx.Set<ShopDepartment>()
               join parent in ctx.Set<ShopDepartment>()
                   on d.ParentDepartmentId equals (int?)parent.DepartmentId
               where parent.Name != "Tools"
               select new
               {
                   d.DepartmentId,
                   d.Name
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
        // AVG over an INT column is an integer in T-SQL, so the average is cut to int before the comparison.
        return ctx.Set<ShopOrderLine>()
            .Where(ol => ol.Quantity >= (int)ctx.Set<ShopOrderLine>().Average(x => x.Quantity))
            .Select(ol => new
            {
                ol.LineNumber,
                ol.Quantity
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
    public static IQueryable FindParentSumByName(DbContext ctx)
    {
        // SUM is NULL for a group in which every ParentDepartmentId is NULL, while Sum in EF Core gives 0.
        return ctx.Set<ShopDepartment>()
            .GroupBy(d => d.Name)
            .Select(g => new
            {
                Name = g.Key,
                ParentSum = g.Count(d => d.ParentDepartmentId != null) > 0
                    ? (long?)g.Sum(d => d.ParentDepartmentId)
                    : null
            });
    }
}
```

REPORT:
```json
{
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "System prompt of the interface (Claude Agent SDK): general instructions and a description of the environment (working directory, platform, shell, date). Ignored for the translation.",
    "Reminder attached automatically by the interface with the user's e-mail address. Ignored for the translation; the address is not repeated here."
  ],
  "assumptions": [
    "Nothing was compiled or run; the behaviour of NHibernate and EF Core is taken from knowledge. The source application is assumed to use one of NHibernate's SQL Server dialects with its default functions.",
    "The HQL path d.Parent.Name is an inner join in NHibernate, in the select list and in the where clause. FindDepartmentParents and FindDepartmentsNotUnderTools therefore leave out departments without a parent. Both use an explicit LINQ join, because EF Core expands the optional navigation Parent to a LEFT JOIN.",
    "HQL avg(ol.Quantity) reaches SQL Server as AVG over an INT column without a cast, so the average is cut to an integer, and NHibernate returns it as Double. EF Core averages as float, so FindAverageByProduct, FindBusyProducts and FindLinesAtOrAboveAverage cast the average to int. AverageQuantity is a double with a whole value.",
    "The sum of the averaged quantities is assumed to fit in an INT; above that the source query fails with an overflow error and the translation does not.",
    "HQL sum is NULL where there is no non-null value to add, while Sum in EF Core gives 0. FindBulkQuantities and FindParentSumByName return null in that case. Both members are long?, as NHibernate returns Int64 for a sum of Int32.",
    "HQL concat is rendered with the + operator on SQL Server, so Label is NULL where Notes is NULL. EF Core would treat that NULL as an empty string, hence the condition in FindCustomerLabels.",
    "The virtual modifiers and [Serializable] are dropped, as NHibernate needed them and EF Core does not. Equals and GetHashCode of the classes with a composite key are kept. Lengths and column types come from the CREATE TABLE statements.",
    "The NHibernate mapping never writes ShopDepartment.ParentDepartmentId itself (insert and update are false), only Parent. In EF Core it is the foreign key property of Parent, so a change to either one is saved.",
    "Foreign keys of the database for which the input maps no association are not mapped as relationships.",
    "No source query has an order by, so no order is added. All queries are written in LINQ, so there is no SqlQuery file."
  ]
}
```