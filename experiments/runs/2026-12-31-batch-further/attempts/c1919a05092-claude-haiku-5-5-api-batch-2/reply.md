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

[PrimaryKey(nameof(CompanyId), nameof(OrderId), nameof(LineNumber))]
[Table("ShopOrderLines", Schema = "{{schema}}")]
public class ShopOrderLine
{
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("CompanyId")]
    public int CompanyId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("OrderId")]
    public int OrderId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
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

[PrimaryKey(nameof(CompanyId), nameof(OrderId), nameof(LineNumber), nameof(AllocationId))]
[Table("ShopOrderLineAllocations", Schema = "{{schema}}")]
public class ShopOrderLineAllocation
{
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("CompanyId")]
    public int CompanyId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("OrderId")]
    public int OrderId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("LineNumber")]
    public int LineNumber { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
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

FILE: FindProductLineDescriptionsRow.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[NotMapped]
public class FindProductLineDescriptionsRow
{
    public int ProductId { get; set; }

    public string ProductName { get; set; } = null!;

    public string? Descriptions { get; set; }
}
```

FILE: FindAllocationNotesRow.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[NotMapped]
public class FindAllocationNotesRow
{
    public int CompanyId { get; set; }

    public int OrderId { get; set; }

    public int LineNumber { get; set; }

    public string? Notes { get; set; }
}
```

FILE: FindCustomerLabels.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindCustomerLabelsQueries
{
    public static IQueryable FindCustomerLabels(DbContext ctx) =>
        ctx.Set<ShopCustomer>()
            .Select(c => new { c.CustomerId, Label = c.Name + " (" + c.Notes + ")" });
}
```

FILE: FindProductLineDescriptions.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindProductLineDescriptionsQueries
{
    private const string Sql = """
        SELECT p.ProductId AS ProductId,
               p.ProductName AS ProductName,
               (SELECT STRING_AGG(ol.Description, '; ') WITHIN GROUP (ORDER BY ol.LineNumber ASC)
                FROM [{{schema}}].[ShopOrderLines] AS ol
                WHERE ol.ProductId = p.ProductId AND ol.Quantity > 2) AS Descriptions
        FROM [{{schema}}].[ShopProducts] AS p
        WHERE p.UnitPrice > 20
        """;

    public static IQueryable FindProductLineDescriptions(DbContext ctx) =>
        ctx.Database.SqlQueryRaw<FindProductLineDescriptionsRow>(Sql);
}
```

FILE: FindProductLineDescriptions.sql | SqlQuery
```sql
SELECT p.ProductId AS ProductId,
       p.ProductName AS ProductName,
       (SELECT STRING_AGG(ol.Description, '; ') WITHIN GROUP (ORDER BY ol.LineNumber ASC)
        FROM [{{schema}}].[ShopOrderLines] AS ol
        WHERE ol.ProductId = p.ProductId AND ol.Quantity > 2) AS Descriptions
FROM [{{schema}}].[ShopProducts] AS p
WHERE p.UnitPrice > 20
```

FILE: FindParentSumByName.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindParentSumByNameQueries
{
    public static IQueryable FindParentSumByName(DbContext ctx) =>
        ctx.Set<ShopDepartment>()
            .GroupBy(d => d.Name)
            .Select(g => new { Name = g.Key, ParentSum = g.Sum(d => (long?)d.ParentDepartmentId) });
}
```

FILE: FindCustomersByLabel.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindCustomersByLabelQueries
{
    public static IQueryable FindCustomersByLabel(DbContext ctx) =>
        ctx.Set<ShopCustomer>()
            .Where(c => (c.Name + " " + c.Notes).Contains("e"))
            .Select(c => new { c.CustomerId, c.Name });
}
```

FILE: FindAllocationNotes.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindAllocationNotesQueries
{
    private const string Sql = """
        SELECT a.CompanyId AS CompanyId,
               a.OrderId AS OrderId,
               a.LineNumber AS LineNumber,
               STRING_AGG(a.Notes, '; ') WITHIN GROUP (ORDER BY a.AllocationId ASC) AS Notes
        FROM [{{schema}}].[ShopOrderLineAllocations] AS a
        GROUP BY a.CompanyId, a.OrderId, a.LineNumber
        """;

    public static IQueryable FindAllocationNotes(DbContext ctx) =>
        ctx.Database.SqlQueryRaw<FindAllocationNotesRow>(Sql);
}
```

FILE: FindAllocationNotes.sql | SqlQuery
```sql
SELECT a.CompanyId AS CompanyId,
       a.OrderId AS OrderId,
       a.LineNumber AS LineNumber,
       STRING_AGG(a.Notes, '; ') WITHIN GROUP (ORDER BY a.AllocationId ASC) AS Notes
FROM [{{schema}}].[ShopOrderLineAllocations] AS a
GROUP BY a.CompanyId, a.OrderId, a.LineNumber
```

FILE: FindProductsAtOrAboveLinkSum.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindProductsAtOrAboveLinkSumQueries
{
    public static IQueryable FindProductsAtOrAboveLinkSum(DbContext ctx) =>
        ctx.Set<ShopProduct>()
            .Where(p => p.ProductId >= ctx.Set<ShopProductLink>()
                .Where(l => l.FromProductId == p.ProductId)
                .Sum(l => (long?)l.LinkId))
            .Select(p => new { p.ProductId });
}
```

FILE: FindDisplayNames.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindDisplayNamesQueries
{
    public static IQueryable FindDisplayNames(DbContext ctx) =>
        ctx.Set<ShopCustomer>()
            .Select(c => new { c.CustomerId, DisplayName = (c.Name + " (" + c.Notes + ")") ?? c.Name });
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
    "The table ShopOrders has no input entity, so no entity class maps it and no navigation points to it; the translation maps only the six tables that the input maps.",
    "The nested classes OrderLineId and OrderLineAllocationId exist only to serve the Java @IdClass; they have no counterpart in Entity Framework Core. Composite keys are declared with [PrimaryKey] on the class.",
    "Keys that the input does not generate (ShopProducts.ProductId, ShopDepartments.DepartmentId, ShopProductLinks.LinkId, and the integer parts of composite keys) carry DatabaseGenerated(None), because Entity Framework Core would otherwise treat a single integer key as an identity column by convention.",
    "ShopDepartment keeps the scalar ParentDepartmentId and the navigation parent, both on the same column. The Java insertable=false and updatable=false cannot be expressed with attributes alone; the queries only read, so this has no effect on them.",
    "Only the scalar columns and the self-referencing navigation of ShopDepartment are mapped; no other navigation was added, because no query uses one.",
    "Hibernate renders concat(...) on SQL Server with the + operator, so a NULL argument makes the result NULL. This is my decision, since I could not verify it. The translation therefore uses + without a NULL guard. If Hibernate instead renders CONCAT (NULL treated as an empty string), the results of FindCustomerLabels, FindDisplayNames and FindCustomersByLabel differ for customers whose Notes is NULL.",
    "coalesce(concat(...), c.Name) in FindDisplayNames is translated as ?? over the concatenation. Because Name is NOT NULL, the fallback is never reached.",
    "Hibernate renders listagg(...) within group (order by ...) on SQL Server as STRING_AGG(...) WITHIN GROUP (ORDER BY ...). STRING_AGG ignores NULL values, and it yields NULL for an empty group.",
    "The ordering in FindProductLineDescriptions and FindAllocationNotes uses only the ordering column the source names. Ties (for example, the same LineNumber in two orders, or the same AllocationId in two lines) have no defined order in the source, and none is added here.",
    "Hibernate's sum over an integer attribute returns Long. The translation casts the operand to long? (SUM over bigint), which avoids int overflow and gives a nullable result that is NULL for an empty or all-NULL group, as the source does.",
    "In FindProductsAtOrAboveLinkSum the correlated sum is NULL when a product has no links, so the comparison is unknown and the product is excluded, as in the source.",
    "FindProductLineDescriptions and FindAllocationNotes cannot be expressed in LINQ with the required ordering inside string aggregation, so they use SqlQueryRaw with a SQL text. The SQL text is in the matching .sql file and is repeated as a constant in the C# file, because the caller compiles the C# file alone and no file is read at run time. The SQL has no trailing semicolon, so that Entity Framework Core can wrap it in a subquery when the caller composes it.",
    "The result classes FindProductLineDescriptionsRow and FindAllocationNotesRow are marked [NotMapped], so the caller does not register them as entity types; they serve as the element types of the SqlQueryRaw calls.",
    "The Sku column is VARCHAR(32), mapped with TypeName varchar(32); UnitPrice is DECIMAL(18,4), mapped with TypeName decimal(18,4); string columns use MaxLength for NVARCHAR lengths.",
    "The query methods return the non-generic IQueryable, because the element types are anonymous types or result classes; the class holding each method is named <QueryName>Queries, since a class cannot share the name of its own method.",
    "The C# nullability of the string properties follows the NOT NULL and NULL definitions of the columns; the non-nullable strings are initialized with null! to keep the compiler quiet."
  ]
}
```