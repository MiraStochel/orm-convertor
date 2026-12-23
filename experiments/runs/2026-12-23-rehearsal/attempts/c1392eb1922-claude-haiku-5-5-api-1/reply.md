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
[PrimaryKey("CompanyId", "OrderId")]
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
[PrimaryKey("CompanyId", "OrderId", "LineNumber")]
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

    [Precision(18, 4)]
    [Column("UnitPrice")]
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
[PrimaryKey("CompanyId", "OrderId", "LineNumber", "AllocationId")]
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

    [Precision(18, 4)]
    [Column("UnitPrice")]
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

    [ForeignKey("ParentDepartmentId")]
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
        return ctx.Set<ShopDepartment>()
            .Select(d => new
            {
                DepartmentId = d.DepartmentId,
                ParentName = d.Parent?.Name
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
        return ctx.Set<ShopOrderLine>()
            .GroupBy(ol => ol.ProductId)
            .Select(g => new
            {
                ProductId = g.Key,
                AverageQuantity = (double)(g.Sum(ol => (long)ol.Quantity) / g.Count())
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
        return ctx.Set<ShopProduct>()
            .Select(p => new
            {
                ProductId = p.ProductId,
                BulkQuantity = ctx.Set<ShopOrderLine>()
                    .Where(ol => ol.ProductId == p.ProductId && ol.Quantity > 10)
                    .Sum(ol => (long?)ol.Quantity)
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
        return ctx.Set<ShopOrderLine>()
            .GroupBy(ol => ol.ProductId)
            .Where(g => g.Sum(ol => (long)ol.Quantity) / g.Count() > 5)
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
    public static IQueryable FindCustomerLabels(DbContext ctx)
    {
        return ctx.Set<ShopCustomer>()
            .Select(c => new
            {
                CustomerId = c.CustomerId,
                Label = c.Name + " (" + c.Notes + ")"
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
    public static IQueryable FindLinesAtOrAboveAverage(DbContext ctx)
    {
        return ctx.Set<ShopOrderLine>()
            .Where(ol => ol.Quantity >= (
                ctx.Set<ShopOrderLine>().Sum(x => (long?)x.Quantity)
                / ctx.Set<ShopOrderLine>().Count()))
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
    public static IQueryable FindParentSumByName(DbContext ctx)
    {
        return ctx.Set<ShopDepartment>()
            .GroupBy(d => d.Name)
            .Select(g => new
            {
                Name = g.Key,
                ParentSum = g.Sum(d => (long?)d.ParentDepartmentId)
            });
    }
}
```

REPORT:
```json
{
  "model": "Claude (Anthropic large language model), version not stated",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The mapping file Shop.hbm.xml is not emitted as a file: its content is carried by the data annotations and the [PrimaryKey] attribute of the entity classes in Shop.cs. The eight .hql files each become one CSharpQuery file; no SqlQuery file is needed because every query is written in LINQ.",
    "Entity classes are all in one file, Shop.cs, in namespace Shop with the tables in schema {{schema}}. Composite keys use the class-level [PrimaryKey] attribute with string names, since nameof cannot be used on class-level attributes. ShopCustomer uses an identity key; the other entities use DatabaseGenerated None, matching the assigned generators of the mapping.",
    "Column types: ShopProduct.Sku is mapped with TypeName varchar(32) to match the AnsiString mapping; ShopOrder.PlacedAt uses datetime2(3); UnitPrice uses precision 18, scale 4. Nullability follows the table (Notes, ParentDepartmentId and the allocation Notes are nullable).",
    "ShopDepartment.Parent is a self-reference on ParentDepartmentId declared with [ForeignKey]. The NHibernate read-only (insert=false, update=false) setting of ParentDepartmentId is not reproduced: EF Core writes that column too. No other navigation properties are added, because the input has none, so the other foreign keys of the database are not mapped as relationships.",
    "Every query method returns the non-generic IQueryable, since each returns a projection built from anonymous types. Each query class is named <Name>Query so that it does not share its name with its method.",
    "Implicit joins: in the select clause, d.Parent.Name is treated as a left outer join (NHibernate's select-clause implicit join), so ParentName is null for root departments. In the where clause, d.Parent.Name is an inner join, so FindDepartmentsNotUnderTools keeps only departments that have a parent whose name is not 'Tools'. The translation states this with d.Parent != null, because EF Core with null semantics otherwise keeps root departments.",
    "avg(int) truncation: SQL Server AVG over an int column returns an int, truncated toward zero, and NHibernate passes that value on as a double. The translation reproduces it as (long) sum divided by count using integer division, cast to double. This applies to FindAverageByProduct (AverageQuantity), FindBusyProducts (having avg > 5) and the threshold of FindLinesAtOrAboveAverage. The truncated threshold is computed over the whole table, as the HQL subquery does. The nullable sum in that subquery makes an empty table yield no rows instead of a divide-by-zero error.",
    "sum results: the HQL sum over an integer yields a Long in NHibernate, so the translation uses (long?) selectors. The result is null when a group or subquery has no non-null value, matching SQL SUM. Overflow behaviour differs from SQL only if the sum exceeds the range of int, which the bigint sum avoids.",
    "concat in NHibernate on SQL Server is rendered with the + operator, so a null Notes makes Label null (with CONCAT_NULL_YIELDS_NULL on). The translation uses the C# + operator, which EF Core renders as SQL +.",
    "GROUP BY on Name with collation SQL_Latin1_General_CP1_CI_AS merges case variants in both the source SQL and the translated SQL, so the groups are the same; the name shown for a merged group is an arbitrary row, as in the source.",
    "The class and method names keep the names of the HQL queries. Property names of the anonymous types carry the select aliases of the HQL. No entity is an owned type, complex type or keyless type, so the DTO classes are not needed."
  ]
}
```