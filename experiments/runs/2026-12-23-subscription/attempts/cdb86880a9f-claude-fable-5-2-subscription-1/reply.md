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
using System.Linq;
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
                Label = c.Notes == null
                    ? null
                    : c.Name + " (" + c.Notes + ")"
            });
    }
}
```

FILE: FindProductLineDescriptions.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindProductLineDescriptionsQuery
{
    public static IQueryable FindProductLineDescriptions(DbContext ctx)
    {
        var descriptions = ctx.Set<ShopOrderLine>()
            .Where(ol => ol.Quantity > 2)
            .GroupBy(ol => ol.ProductId)
            .Select(g => new
            {
                ProductId = g.Key,
                Descriptions = string.Join("; ", g.OrderBy(ol => ol.LineNumber).Select(ol => ol.Description))
            });

        return from p in ctx.Set<ShopProduct>()
               where p.UnitPrice > 20m
               join d in descriptions on p.ProductId equals d.ProductId into matches
               from d in matches.DefaultIfEmpty()
               select new
               {
                   ProductId = p.ProductId,
                   ProductName = p.ProductName,
                   Descriptions = (string?)d!.Descriptions
               };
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

FILE: FindCustomersByLabel.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindCustomersByLabelQuery
{
    public static IQueryable FindCustomersByLabel(DbContext ctx)
    {
        return ctx.Set<ShopCustomer>()
            .Where(c => c.Notes != null
                && EF.Functions.Like(c.Name + " " + c.Notes, "%e%"))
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
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindAllocationNotesQuery
{
    public static IQueryable FindAllocationNotes(DbContext ctx)
    {
        return ctx.Set<ShopOrderLineAllocation>()
            .GroupBy(a => new { a.CompanyId, a.OrderId, a.LineNumber })
            .Select(g => new
            {
                CompanyId = g.Key.CompanyId,
                OrderId = g.Key.OrderId,
                LineNumber = g.Key.LineNumber,
                Notes = g.Count(a => a.Notes != null) > 0
                    ? string.Join("; ", g.Where(a => a.Notes != null).OrderBy(a => a.AllocationId).Select(a => a.Notes))
                    : null
            });
    }
}
```

FILE: FindProductsAtOrAboveLinkSum.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindProductsAtOrAboveLinkSumQuery
{
    public static IQueryable FindProductsAtOrAboveLinkSum(DbContext ctx)
    {
        var links = ctx.Set<ShopProductLink>();

        return ctx.Set<ShopProduct>()
            .Where(p => links.Any(l => l.FromProductId == p.ProductId)
                && p.ProductId >= links.Where(l => l.FromProductId == p.ProductId).Sum(l => l.LinkId))
            .Select(p => new
            {
                ProductId = p.ProductId
            });
    }
}
```

FILE: FindDisplayNames.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindDisplayNamesQuery
{
    public static IQueryable FindDisplayNames(DbContext ctx)
    {
        return ctx.Set<ShopCustomer>()
            .Select(c => new
            {
                CustomerId = c.CustomerId,
                DisplayName = c.Notes == null
                    ? c.Name
                    : c.Name + " (" + c.Notes + ")"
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
    "The interface supplied a system reminder holding the user's e-mail address; it was ignored and is not repeated here.",
    "The interface supplied a system prompt describing the environment (working directory, platform, shell, OS version, current date) and handling rules for downloaded files; none of it was used for the translation.",
    "The system prompt named the model and the agent SDK; this was used only to fill the 'model' field of this report."
  ],
  "assumptions": [
    "Neither I nor the interface searched the web, ran code, read or wrote files, or used any tool. This corrected answer was not compiled or executed; the only verification is the check result quoted in the message, which applied to the previous answer.",
    "The check found that the three concat queries differed while the other four agreed. I concluded that Hibernate 7.4.5 renders HQL concat() on SQL Server with the + operator, not the CONCAT function, so with CONCAT_NULL_YIELDS_NULL on a NULL operand makes the whole result NULL. The check does not show the expected rows, so this reading is inferred, not confirmed.",
    "Following that reading: FindCustomerLabels returns a null Label when Notes is NULL; FindCustomersByLabel excludes customers whose Notes is NULL, because NULL LIKE '%e%' is not true; FindDisplayNames falls back to Name when Notes is NULL. The null cases are written as explicit conditions, so the result does not depend on how EF Core translates string concatenation with a nullable operand.",
    "Name is NOT NULL in the table, so only Notes can make a concatenation NULL.",
    "Hibernate renders listagg ... within group as STRING_AGG ... WITHIN GROUP on SQL Server 2022: NULL elements are skipped and the result is NULL when there is no non-NULL element. FindAllocationNotes filters NULL notes and returns null when a group has no non-NULL note; FindProductLineDescriptions uses a left join to a grouped subquery so products without matching lines get null. Both queries agreed in the check and are unchanged.",
    "Hibernate's listagg emulation may cast the aggregated argument to varchar(max); the LINQ translation does not. I assumed the aggregated Description and Notes values contain only characters representable in code page 1252 and that each aggregated string stays under 4000 characters, so both forms return the same text.",
    "Hibernate's sum() returns NULL when there is no non-NULL input, while EF Core's Sum returns 0. FindParentSumByName returns null for groups whose ParentDepartmentId values are all NULL; FindProductsAtOrAboveLinkSum adds an Any() check so products without links are excluded. Both queries agreed in the check and are unchanged.",
    "Hibernate types sum() over an Integer as Long, so ParentSum is projected as long?; I assumed the caller compares integer values numerically.",
    "LIKE '%e%' is evaluated by the server under the case-insensitive database collation in both versions.",
    "The queries have no ORDER BY, so row order is unspecified in both versions and I assumed the caller compares rows irrespective of order. In FindProductLineDescriptions, order lines of one product that share a LineNumber across orders have an unspecified relative order in the source as well.",
    "The nested IdClass types OrderLineId and OrderLineAllocationId are not emitted as classes: EF Core expresses the composite keys with [PrimaryKey], and a nested public class in an entity file would be registered as an entity type.",
    "The input has no entity for ShopOrders, so none was created.",
    "The many-to-one field 'parent' of ShopDepartment is kept under its original lower-case name as a navigation with [ForeignKey(nameof(ParentDepartmentId))].",
    "Java Integer identifiers and non-nullable columns map to int, the nullable ParentDepartmentId to int?, BigDecimal to decimal with decimal(18,4), and Sku to varchar(32). Keys not generated by the database are marked DatabaseGeneratedOption.None; ShopCustomers.CustomerId is marked Identity.",
    "Each query class is named <QueryName>Query and its single method carries the query name, because C# forbids a member with the same name as its enclosing type.",
    "No query was written as raw SQL, so there is no SqlQuery file."
  ]
}
```