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
    public int CustomerId { get; set; }

    [Required]
    [MaxLength(100)]
    [Column("Name")]
    public string Name { get; set; } = null!;

    [MaxLength(400)]
    [Column("Notes")]
    public string? Notes { get; set; }
}
```

FILE: ShopOrderLine.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop;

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
}
```

FILE: ShopOrderLineAllocation.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop;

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
    public int ProductId { get; set; }

    [Required]
    [MaxLength(100)]
    [Column("ProductName")]
    public string ProductName { get; set; } = null!;

    [Required]
    [Column("Sku", TypeName = "varchar(32)")]
    public string Sku { get; set; } = null!;

    [Column("UnitPrice", TypeName = "decimal(18,4)")]
    public decimal UnitPrice { get; set; }

    [Column("IsDiscontinued")]
    public bool IsDiscontinued { get; set; }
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
    public int DepartmentId { get; set; }

    [Column("ParentDepartmentId")]
    public int? ParentDepartmentId { get; set; }

    [ForeignKey(nameof(ParentDepartmentId))]
    public ShopDepartment? parent { get; set; }

    [Required]
    [MaxLength(100)]
    [Column("Name")]
    public string Name { get; set; } = null!;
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
    public int LinkId { get; set; }

    [Column("FromProductId")]
    public int FromProductId { get; set; }

    [Column("ToProductId")]
    public int ToProductId { get; set; }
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
        // Hibernate renders concat() with the T-SQL "+" operator: a NULL argument makes the whole label NULL.
        return ctx.Set<ShopCustomer>()
            .Select(c => new
            {
                c.CustomerId,
                Label = c.Notes == null ? (string?)null : c.Name + " (" + c.Notes + ")"
            });
    }
}
```

FILE: FindProductLineDescriptions.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindProductLineDescriptionsQuery
{
    public static IQueryable FindProductLineDescriptions(DbContext ctx)
    {
        // One row per product that has at least one qualifying line; the left join below
        // leaves Descriptions NULL for a product without such a line, as the scalar subquery does.
        var lines = ctx.Set<ShopOrderLine>()
            .Where(ol => ol.Quantity > 2)
            .GroupBy(ol => ol.ProductId)
            .Select(g => new
            {
                ProductId = g.Key,
                Descriptions = string.Join("; ", g.OrderBy(ol => ol.LineNumber).Select(ol => ol.Description))
            });

        return from p in ctx.Set<ShopProduct>()
               where p.UnitPrice > 20m
               join l in lines on p.ProductId equals l.ProductId into lj
               from l in lj.DefaultIfEmpty()
               select new
               {
                   p.ProductId,
                   p.ProductName,
                   Descriptions = (string?)l!.Descriptions
               };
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
        // SQL SUM yields NULL when the group has no non-NULL value; EF Core's Sum would yield 0.
        return ctx.Set<ShopDepartment>()
            .GroupBy(d => d.Name)
            .Select(g => new
            {
                Name = g.Key,
                ParentSum = g.Count(d => d.ParentDepartmentId != null) == 0
                    ? (long?)null
                    : g.Sum(d => (long?)d.ParentDepartmentId)
            });
    }
}
```

FILE: FindCustomersByLabel.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindCustomersByLabelQuery
{
    public static IQueryable FindCustomersByLabel(DbContext ctx)
    {
        // A NULL Notes makes the concatenation NULL in the source query, so the row is not returned.
        return ctx.Set<ShopCustomer>()
            .Where(c => c.Notes != null && EF.Functions.Like(c.Name + " " + c.Notes, "%e%"))
            .Select(c => new
            {
                c.CustomerId,
                c.Name
            });
    }
}
```

FILE: FindAllocationNotes.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindAllocationNotesQuery
{
    public static IQueryable FindAllocationNotes(DbContext ctx)
    {
        // STRING_AGG skips NULL values and yields NULL when no non-NULL value exists in the group.
        return ctx.Set<ShopOrderLineAllocation>()
            .GroupBy(a => new { a.CompanyId, a.OrderId, a.LineNumber })
            .Select(g => new
            {
                g.Key.CompanyId,
                g.Key.OrderId,
                g.Key.LineNumber,
                Notes = g.Count(a => a.Notes != null) == 0
                    ? (string?)null
                    : string.Join("; ", g.Where(a => a.Notes != null).OrderBy(a => a.AllocationId).Select(a => a.Notes))
            });
    }
}
```

FILE: FindProductsAtOrAboveLinkSum.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindProductsAtOrAboveLinkSumQuery
{
    public static IQueryable FindProductsAtOrAboveLinkSum(DbContext ctx)
    {
        IQueryable<ShopProductLink> links = ctx.Set<ShopProductLink>();

        // The source subquery yields NULL for a product without links, so the comparison is not true
        // and the product is not returned; EF Core's Sum would yield 0, hence the Any() guard.
        return ctx.Set<ShopProduct>()
            .Where(p => links.Any(l => l.FromProductId == p.ProductId)
                && p.ProductId >= links.Where(l => l.FromProductId == p.ProductId).Sum(l => (long)l.LinkId))
            .Select(p => new
            {
                p.ProductId
            });
    }
}
```

FILE: FindDisplayNames.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindDisplayNamesQuery
{
    public static IQueryable FindDisplayNames(DbContext ctx)
    {
        // coalesce(concat(...), Name): the concatenation is NULL exactly when Notes is NULL.
        return ctx.Set<ShopCustomer>()
            .Select(c => new
            {
                c.CustomerId,
                DisplayName = c.Notes == null ? c.Name : c.Name + " (" + c.Notes + ")"
            });
    }
}
```

REPORT:
```json
{
  "model": "Fable 5.2 (claude-fable-5-2)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface attached a system reminder with the user's e-mail address; it was ignored and is not used anywhere in the translation.",
    "The interface's system prompt described the local environment (working directory, platform, shell, OS version, current date) and named the model; only the model name was used, to fill the model field of this report."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation rests on what I know of Hibernate ORM 7 and EF Core 10.",
    "Hibernate's SQL Server dialect renders HQL concat() with the T-SQL + operator, so with CONCAT_NULL_YIELDS_NULL on a NULL Notes makes the whole concatenation NULL. EF Core wraps nullable operands of a string concatenation in COALESCE(.., N''), so the three concat queries test Notes for NULL explicitly: FindCustomerLabels returns a NULL Label, FindCustomersByLabel drops the row, FindDisplayNames falls back to Name.",
    "Hibernate renders listagg(.., '; ') within group (order by ..) as STRING_AGG(.., '; ') WITHIN GROUP (ORDER BY ..), which skips NULL values and yields NULL when there is no non-NULL value. EF Core translates string.Join over a group to COALESCE(STRING_AGG(COALESCE(x, N''), ..), N''). FindAllocationNotes therefore filters NULL notes inside the aggregate and returns NULL when the group has no non-NULL note.",
    "FindAllocationNotes assumes EF Core applies the Where filter inside the aggregate around its own COALESCE of the element, that is CASE WHEN Notes IS NOT NULL THEN COALESCE(Notes, N'') END, so that NULL notes are skipped rather than joined as empty strings.",
    "FindProductLineDescriptions rewrites the correlated scalar subquery as a LEFT JOIN to a subquery grouped by ProductId over the lines with Quantity > 2. A product without such a line gets a NULL Descriptions, as in the source.",
    "Where several qualifying lines of one product share a LineNumber, the order of their descriptions inside the aggregated string is undefined in the source query and in the translation alike.",
    "SQL SUM yields NULL when there is no non-NULL input, while EF Core's Sum yields 0. FindParentSumByName returns NULL for a group without a non-NULL ParentDepartmentId. FindProductsAtOrAboveLinkSum adds an EXISTS guard so that a product without links is not returned, as the comparison with NULL in the source is not true.",
    "Hibernate types sum() over an Integer attribute as Long, so ParentSum is returned as long?. Both sums are computed over values cast to bigint; this differs from the source only where the source would fail with an int arithmetic overflow.",
    "The nested IdClass types OrderLineId and OrderLineAllocationId are not translated. EF Core needs no id class, and a public class in an entity file would be registered as an entity type; the composite keys are declared with [PrimaryKey] instead.",
    "The input has no entity for the table ShopOrders, so none is created; the entities carry no navigation other than ShopDepartment.parent.",
    "ShopDepartment.parent keeps its lower-case name and is mapped with [ForeignKey] to ParentDepartmentId, giving an optional self-referencing many-to-one relationship without an inverse navigation.",
    "Java Integer key attributes and attributes with nullable = false are mapped to non-nullable int; ShopDepartment.ParentDepartmentId is mapped to int?.",
    "A C# member cannot carry the name of its enclosing type, so each query file holds a public static class named <QueryName>Query whose single public static method carries the query name, for example FindCustomerLabelsQuery.FindCustomerLabels(DbContext ctx).",
    "Every query method returns the non-generic IQueryable over an anonymous type whose members carry the aliases of the source select list. FindProductsAtOrAboveLinkSum returns objects with the single member ProductId rather than bare values.",
    "No query has an ORDER BY, so the order of the returned rows is unspecified in the source and in the translation.",
    "All queries are written in LINQ, so there is no file of role SqlQuery."
  ]
}
```