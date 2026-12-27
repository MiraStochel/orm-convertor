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
    [Column("Name")]
    public string Name { get; set; } = null!;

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
    public string Description { get; set; } = null!;

    [Column("Quantity")]
    public int Quantity { get; set; }

    [Column("UnitPrice")]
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
    [Column("ProductName")]
    public string ProductName { get; set; } = null!;

    [Required]
    [Column("Sku")]
    public string Sku { get; set; } = null!;

    [Column("UnitPrice")]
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
using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindCustomerLabelsQuery
{
    public static IQueryable FindCustomerLabels(DbContext ctx)
    {
        // Hibernate renders concat(...) on SQL Server with the + operator, so a NULL operand makes the whole label NULL.
        return ctx.Set<ShopCustomer>()
            .Select(c => new
            {
                CustomerId = c.CustomerId,
                Label = c.Notes == null ? null : c.Name + " (" + c.Notes + ")"
            });
    }
}
```

FILE: FindProductLineDescriptions.cs | CSharpQuery
```csharp
using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindProductLineDescriptionsQuery
{
    public static IQueryable FindProductLineDescriptions(DbContext ctx)
    {
        IQueryable<ShopOrderLine> orderLines = ctx.Set<ShopOrderLine>();

        // The GROUP BY inside the scalar subquery makes it return no row (NULL) when no order line matches,
        // as STRING_AGG does in the source query, instead of the empty string of string.Join.
        return ctx.Set<ShopProduct>()
            .Where(p => p.UnitPrice > 20m)
            .Select(p => new
            {
                ProductId = p.ProductId,
                ProductName = p.ProductName,
                Descriptions = orderLines
                    .Where(ol => ol.ProductId == p.ProductId && ol.Quantity > 2)
                    .GroupBy(ol => ol.ProductId)
                    .Select(g => string.Join("; ", g.OrderBy(ol => ol.LineNumber).Select(ol => ol.Description)))
                    .FirstOrDefault()
            });
    }
}
```

FILE: FindParentSumByName.cs | CSharpQuery
```csharp
using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindParentSumByNameQuery
{
    public static IQueryable FindParentSumByName(DbContext ctx)
    {
        // SUM over only NULL values is NULL in the source query; EF Core would return 0, so the case is handled explicitly.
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
using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindCustomersByLabelQuery
{
    public static IQueryable FindCustomersByLabel(DbContext ctx)
    {
        // The concatenation is NULL when Notes is NULL, so such rows never satisfy the LIKE of the source query.
        return ctx.Set<ShopCustomer>()
            .Where(c => c.Notes != null && EF.Functions.Like(c.Name + " " + c.Notes, "%e%"))
            .Select(c => new
            {
                CustomerId = c.CustomerId,
                Name = c.Name
            });
    }
}
```

FILE: FindAllocationNotes.cs | CSharpQuery
```csharp
using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindAllocationNotesQuery
{
    public static IQueryable FindAllocationNotes(DbContext ctx)
    {
        // STRING_AGG skips NULL values and returns NULL when a group has no non-NULL value;
        // string.Join would turn both cases into empty strings, so both are handled explicitly.
        return ctx.Set<ShopOrderLineAllocation>()
            .GroupBy(a => new { a.CompanyId, a.OrderId, a.LineNumber })
            .Select(g => new
            {
                CompanyId = g.Key.CompanyId,
                OrderId = g.Key.OrderId,
                LineNumber = g.Key.LineNumber,
                Notes = g.Count(a => a.Notes != null) == 0
                    ? null
                    : string.Join("; ", g.Where(a => a.Notes != null).OrderBy(a => a.AllocationId).Select(a => a.Notes))
            });
    }
}
```

FILE: FindProductsAtOrAboveLinkSum.cs | CSharpQuery
```csharp
using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindProductsAtOrAboveLinkSumQuery
{
    public static IQueryable FindProductsAtOrAboveLinkSum(DbContext ctx)
    {
        IQueryable<ShopProductLink> links = ctx.Set<ShopProductLink>();

        // The source subquery yields NULL when a product has no link, so the comparison is not true and the row is dropped;
        // EF Core would compare with 0, so the existence of a link is required explicitly.
        return ctx.Set<ShopProduct>()
            .Where(p => links.Any(l => l.FromProductId == p.ProductId)
                && p.ProductId >= links.Where(l => l.FromProductId == p.ProductId).Sum(l => (long)l.LinkId))
            .Select(p => new
            {
                ProductId = p.ProductId
            });
    }
}
```

FILE: FindDisplayNames.cs | CSharpQuery
```csharp
using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindDisplayNamesQuery
{
    public static IQueryable FindDisplayNames(DbContext ctx)
    {
        // concat(...) is NULL when Notes is NULL (the + operator on SQL Server), and coalesce then falls back to Name.
        return ctx.Set<ShopCustomer>()
            .Select(c => new
            {
                CustomerId = c.CustomerId,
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
    "A system reminder attached by the interface containing the user's e-mail address: ignored and not reproduced.",
    "An environment description supplied by the interface (working directory, platform, shell, OS version, current date, handling notes for downloaded files): ignored.",
    "The interface's statement of the model name and model ID: used only to fill the 'model' field of this report."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation rests on recalled behaviour of Hibernate ORM 7 and EF Core 10.",
    "Hibernate's SQL Server dialect renders concat(...) with the T-SQL + operator, so with CONCAT_NULL_YIELDS_NULL on a NULL operand makes the whole result NULL. FindCustomerLabels therefore returns a NULL Label when Notes is NULL, FindDisplayNames falls back to Name, and FindCustomersByLabel drops rows whose Notes is NULL. The LINQ guards on Notes explicitly, so the result does not depend on whether EF Core wraps concatenation operands in COALESCE.",
    "Hibernate renders listagg(...) within group as STRING_AGG(...) WITHIN GROUP (ORDER BY ...) without casting string arguments. NULL values are skipped, and the result is NULL when there is no row or no non-NULL value. EF Core's string.Join translation would give empty strings in these cases, so FindAllocationNotes filters NULL notes and returns NULL for groups without any, and FindProductLineDescriptions uses a grouped scalar subquery that returns NULL when no order line matches.",
    "EF Core translates string.Join over an ordered and filtered grouping to STRING_AGG ... WITHIN GROUP, and translates GroupBy(...).Select(aggregate).FirstOrDefault() inside a projection to a scalar subquery.",
    "The source sum(...) is NULL over no rows or only NULL values, while EF Core translates Sum to COALESCE(SUM(...), 0). FindParentSumByName therefore returns NULL for groups without a non-NULL ParentDepartmentId, and FindProductsAtOrAboveLinkSum requires at least one link to exist.",
    "Sums are computed as bigint (long) to match Hibernate's Long result type for sum over Integer; it is assumed that the source sums do not overflow int on the server.",
    "Columns declared nullable = false (for example Name and Description) are NOT NULL in the database.",
    "The store types of the string columns are unknown, so they are left at EF Core's default mapping (nvarchar(max)). The query literals are pure ASCII, so nvarchar versus varchar literals make no difference under the stated collation.",
    "The decimal columns are mapped without an explicit precision because the actual precision is unknown; this only produces an EF Core model-validation warning and does not affect reading or the literal comparison UnitPrice > 20.",
    "The nested Hibernate IdClass types (OrderLineId, OrderLineAllocationId) are not translated as classes; the composite keys are expressed with [PrimaryKey], since every public class in the entity files would be registered as an entity type.",
    "Java Integer key and non-nullable fields are mapped to int, the nullable ParentDepartmentId to int?. Only ShopCustomer.CustomerId is an identity column; the other keys are marked as not database-generated.",
    "The ManyToOne 'parent' of ShopDepartment is kept as a navigation property named 'parent', with ParentDepartmentId as its foreign-key property.",
    "Each query method is named after its source file and sits in a static class named '<QueryName>Query', because a C# member cannot have the name of its enclosing type. Each returns the non-generic IQueryable over an anonymous type whose members are named after the select-list aliases, including the single-column query FindProductsAtOrAboveLinkSum.",
    "The source queries have no ORDER BY, so none is added; row order is unspecified on both sides. The order of ties inside the aggregated strings (equal LineNumber in FindProductLineDescriptions) is also undetermined on both sides.",
    "No query is written as raw SQL, so there is no SqlQuery file."
  ]
}
```