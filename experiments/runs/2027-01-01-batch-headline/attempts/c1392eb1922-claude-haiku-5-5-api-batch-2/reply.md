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

    [Required]
    [MaxLength(100)]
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

    [Required]
    [MaxLength(200)]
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

    [Required]
    [MaxLength(100)]
    public virtual string ProductName { get; set; } = null!;

    [Required]
    [MaxLength(32)]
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

    [Required]
    [MaxLength(100)]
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
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindDepartmentParentsQuery
{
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
    public static IQueryable FindBulkQuantities(DbContext ctx)
    {
        var lines = ctx.Set<ShopOrderLine>();

        return ctx.Set<ShopProduct>()
            .Select(p => new
            {
                ProductId = p.ProductId,
                BulkQuantity = lines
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
            .Where(g => g.Sum(ol => ol.Quantity) / g.Count() > 5)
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
        var lines = ctx.Set<ShopOrderLine>();

        return lines
            .Where(ol => ol.Quantity >= lines.Sum(x => x.Quantity) / lines.Count())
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
  "model": "Claude, large language model by Anthropic (exact version not stated in this conversation)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The mapping file Shop.hbm.xml is translated into attributes on the classes of Shop.cs; it gets no separate file, since the answer contains only entity, query and SQL roles and no configuration.",
    "Entity classes keep their input names, types and 'virtual' modifiers; non-nullable string properties get '= null!' to avoid nullable warnings. Nullability follows the input (string? for Notes, ParentDepartmentId and the allocation Notes).",
    "Composite keys use the class-level [PrimaryKey] attribute with DatabaseGenerated None on each key property; single keys ShopProduct, ShopDepartment and ShopProductLink use [Key] with DatabaseGenerated None (the tables have no identity); ShopCustomer uses [Key] with DatabaseGenerated Identity.",
    "Column types are declared explicitly: datetime2(3) for PlacedAt, decimal(18,4) for UnitPrice, varchar(32) for Sku (non-Unicode, as the AnsiString mapping implies). MaxLength values follow the DDL.",
    "Only one navigation is mapped: ShopDepartment.Parent, with [ForeignKey(\"ParentDepartmentId\")] and no inverse collection. Other foreign keys of the database (orders to customers, lines to orders and products, links to products, allocations to lines) are not mapped as navigations, because the input classes have no navigation for them and the queries do not need them.",
    "All public classes of Shop.cs are entity types; none is marked [Owned], [ComplexType] or [NotMapped].",
    "Schema placeholder {{schema}} is written in every [Table] attribute, as required.",
    "HQL implicit joins (d.Parent.Name in a select clause, and d.Parent.Name in a where clause) are treated as inner joins, so departments without a parent are excluded from FindDepartmentParents and from FindDepartmentsNotUnderTools. The EF Core translation uses an explicit 'Parent != null' filter to reproduce this.",
    "HQL avg() over an integer column: NHibernate's SQL is 'avg(col)' without a cast, and SQL Server returns an int for AVG over int, so the value is truncated toward zero, and NHibernate reads it as a double. The translation reproduces this with integer arithmetic (SUM / COUNT, integer division in SQL) and casts the result to double in FindAverageByProduct. In FindBusyProducts and FindLinesAtOrAboveAverage the same truncated value is compared. If the source is instead expected to return exact fractional averages, these three spots must change to a float cast of the argument.",
    "HQL sum() over integer arguments returns Int64 in NHibernate, so BulkQuantity and ParentSum are long? and the sums are cast to bigint in the SQL. A sum over no rows (NULL) stays null, as in SQL.",
    "HQL concat() maps to the SQL '+' operator in the SQL Server dialect, so Label is NULL when Notes is NULL (CONCAT_NULL_YIELDS_NULL is on). If the dialect instead uses the CONCAT() function, NULL notes would give a label without the notes part.",
    "The scalar subqueries in FindLinesAtOrAboveAverage and FindBulkQuantities are translated by EF Core as correlated or uncorrelated subqueries from ctx.Set<T>() held in a local variable.",
    "The query methods return a non-generic IQueryable whose elements are anonymous types with members named after the aliases of the select list.",
    "The HQL string literals 'Tools' and ' (' and ')' are compared and concatenated with the collation SQL_Latin1_General_CP1_CI_AS, as the caller supplies it; no explicit collation is set.",
    "The input is HQL and C# only; no SQL text through FromSqlRaw is needed, so no SqlQuery file is produced.",
    "The name of each query class is the query name followed by 'Query', because a class cannot have a method with the name of its enclosing class.",
    "The interface used no tools, searched nothing and consulted no sources."
  ]
}
```