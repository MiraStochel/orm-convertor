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

[Table("ShopOrders", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId))]
public class ShopOrder
{
    [Column("CompanyId")]
    public int CompanyId { get; set; }

    [Column("OrderId")]
    public int OrderId { get; set; }

    [Required]
    [Column("CustomerId")]
    public int CustomerId { get; set; }

    [Required]
    [Column("PlacedAt")]
    public DateTime PlacedAt { get; set; }

    [Required]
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
    public int CompanyId { get; set; }

    [Column("OrderId")]
    public int OrderId { get; set; }

    [Column("LineNumber")]
    public int LineNumber { get; set; }

    [Required]
    [Column("ProductId")]
    public int ProductId { get; set; }

    [Required]
    [MaxLength(200)]
    [Column("Description")]
    public string Description { get; set; } = null!;

    [Required]
    [Column("Quantity")]
    public int Quantity { get; set; }

    [Required]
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
    public int CompanyId { get; set; }

    [Column("OrderId")]
    public int OrderId { get; set; }

    [Column("LineNumber")]
    public int LineNumber { get; set; }

    [Column("AllocationId")]
    public int AllocationId { get; set; }

    [Required]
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
    [Column("Sku")]
    public string Sku { get; set; } = null!;

    [Required]
    [Column("UnitPrice", TypeName = "decimal(18,4)")]
    public decimal UnitPrice { get; set; }

    [Required]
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

    [Required]
    [Column("FromProductId")]
    public int FromProductId { get; set; }

    [Required]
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
    public static IQueryable<object> FindDepartmentParents(DbContext ctx)
    {
        return from d in ctx.Set<ShopDepartment>()
               join p in ctx.Set<ShopDepartment>()
                   on d.ParentDepartmentId!.Value equals p.DepartmentId
               select new { DepartmentId = d.DepartmentId, ParentName = p.Name };
    }
}
```

FILE: FindAverageByProduct.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindAverageByProductQuery
{
    public static IQueryable<object> FindAverageByProduct(DbContext ctx)
    {
        var lines = ctx.Set<ShopOrderLine>();

        return lines
            .GroupBy(ol => ol.ProductId)
            .Select(g => new
            {
                ProductId = g.Key,
                AverageQuantity = g.Average(ol => ol.Quantity)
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
    public static IQueryable<object> FindBulkQuantities(DbContext ctx)
    {
        var lines = ctx.Set<ShopOrderLine>();

        return ctx.Set<ShopProduct>()
            .Select(p => new
            {
                ProductId = p.ProductId,
                BulkQuantity = lines
                    .Where(ol => ol.ProductId == p.ProductId && ol.Quantity > 10)
                    .Sum(ol => (int?)ol.Quantity)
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
    public static IQueryable<object> FindBusyProducts(DbContext ctx)
    {
        var lines = ctx.Set<ShopOrderLine>();

        return lines
            .GroupBy(ol => ol.ProductId)
            .Select(g => new
            {
                ProductId = g.Key,
                AverageQuantity = g.Average(ol => ol.Quantity)
            })
            .Where(x => x.AverageQuantity > 5)
            .Select(x => new { x.ProductId });
    }
}
```

FILE: FindCustomerLabels.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindCustomerLabelsQuery
{
    public static IQueryable<object> FindCustomerLabels(DbContext ctx)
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
    public static IQueryable<object> FindDepartmentsNotUnderTools(DbContext ctx)
    {
        return from d in ctx.Set<ShopDepartment>()
               join p in ctx.Set<ShopDepartment>()
                   on d.ParentDepartmentId!.Value equals p.DepartmentId
               where p.Name != "Tools"
               select new { DepartmentId = d.DepartmentId, Name = d.Name };
    }
}
```

FILE: FindLinesAtOrAboveAverage.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindLinesAtOrAboveAverageQuery
{
    public static IQueryable<object> FindLinesAtOrAboveAverage(DbContext ctx)
    {
        var lines = ctx.Set<ShopOrderLine>();

        return lines
            .Where(ol => ol.Quantity >= lines.Average(x => x.Quantity))
            .Select(ol => new { LineNumber = ol.LineNumber, Quantity = ol.Quantity });
    }
}
```

FILE: FindParentSumByName.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindParentSumByNameQuery
{
    public static IQueryable<object> FindParentSumByName(DbContext ctx)
    {
        return ctx.Set<ShopDepartment>()
            .GroupBy(d => d.Name)
            .Select(g => new
            {
                Name = g.Key,
                ParentSum = g.Sum(d => d.ParentDepartmentId)
            });
    }
}
```

REPORT:

```json
{
  "model": "Claude Sonnet 4.5 (as delivered through this chat interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The previous answer failed to compile because each query file declared a class with the same name as the query method it holds (CS0542: member names cannot be the same as their enclosing type). The C# rule makes it impossible to name a class exactly like the method inside it, so each query class is now named '<QueryName>Query' (e.g. FindAverageByProductQuery) while the method keeps the query's own name (FindAverageByProduct) and takes the single parameter 'ctx', as the task requires. The file names still follow the query names.",
    "The HQL text of each .hql file is the only source of a query; Shop.cs and Shop.hbm.xml are translated into attributes-only entity classes in one file (Shop.cs), keeping every class, property, namespace, Equals/GetHashCode override and CLR type of the input. 'virtual' was dropped (no lazy-loading proxies are configured) and null-forgiving initializers ('= null!') were added so the files compile cleanly with nullable reference types.",
    "Every table is annotated with Schema = \"{{schema}}\" as required, and the column names of the DDL are repeated in [Column] attributes. The decimal columns carry TypeName = \"decimal(18,4)\" to match the precision/scale of the mapping file; no other type name is forced, since the caller neither generates nor validates a schema.",
    "Composite keys use [PrimaryKey] of Microsoft.EntityFrameworkCore; ShopCustomer.CustomerId is marked DatabaseGeneratedOption.Identity (NHibernate 'identity' generator), the assigned keys are marked DatabaseGeneratedOption.None.",
    "ShopDepartment.Parent is mapped with [ForeignKey(nameof(ParentDepartmentId))] on the same column as the scalar property ParentDepartmentId, mirroring the mapping file, which mapped that column twice (once with insert=false update=false). EF Core uses the scalar as the FK property of the self-reference.",
    "HQL implicit path expressions (d.Parent.Name) are assumed to be INNER joins, as the HQL translator emits them; EF Core would emit a LEFT JOIN for this optional self-reference, so FindDepartmentParents and FindDepartmentsNotUnderTools are written as explicit joins on d.ParentDepartmentId!.Value = p.DepartmentId (both keys of type int). FindDepartmentsNotUnderTools gives the same rows under either join type, because a NULL parent name never satisfies '<> \"Tools\"'.",
    "HQL concat() is assumed to reach SQL Server's CONCAT function, where a NULL argument becomes an empty string; c.Notes is therefore coalesced to '' before the '+' concatenation, so a customer without notes yields 'Name ()' rather than NULL.",
    "Aggregates are translated with EF Core's LINQ aggregates over the same column: Average over ShopOrderLine.Quantity in FindAverageByProduct and FindBusyProducts, Sum in FindBulkQuantities and FindParentSumByName. Because those aggregates can be empty, or entirely NULL (FindParentSumByName), the sums are declared int? so that a SQL NULL materialises as null instead of 0. The value T-SQL AVG produces over an INT column (integer truncation, and the CLR type the provider materialises it as) is left to the provider; no cast was added to change it.",
    "FindLinesAtOrAboveAverage keeps the average as an inline scalar subquery: lines.Average(...) is written inside the predicate, not hoisted into a local, so it is translated as a subquery instead of being executed first.",
    "FindBusyProducts' HAVING is expressed as GroupBy -> grouped projection with the aggregate -> filter -> final projection, since a Where placed directly between GroupBy and Select is not translated; the rows are those of HAVING avg(Quantity) > 5.",
    "Query methods return IQueryable<object> so that the anonymous-type projections can be returned (an anonymous type cannot be named in a signature); this relies on the covariance of IQueryable<out T>. Each row is an anonymous type whose members carry the aliases of the HQL select list (LineNumber and Quantity for FindLinesAtOrAboveAverage, which has no explicit aliases).",
    "No SqlQuery files were needed: every query is expressed in LINQ, so no FromSqlRaw/SqlQueryRaw and no .sql file appear.",
    "I did not search the web, open any repository or link, run any code, or read or write any file; no tool was used and no context beyond this message (no memory, saved facts, custom instructions, project or uploaded file) was supplied or used."
  ]
}
```