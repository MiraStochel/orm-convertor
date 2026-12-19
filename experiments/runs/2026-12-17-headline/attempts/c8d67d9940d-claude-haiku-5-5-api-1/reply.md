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
    public int CompanyId { get; set; }

    [Column("OrderId")]
    public int OrderId { get; set; }

    [Column("LineNumber")]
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

FILE: ProductLineDescriptionRow.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[NotMapped]
public class ProductLineDescriptionRow
{
    public int ProductId { get; set; }

    public string ProductName { get; set; } = null!;

    public string? Descriptions { get; set; }
}
```

FILE: AllocationNotesRow.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[NotMapped]
public class AllocationNotesRow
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

public static class FindCustomerLabelsQuery
{
    public static IQueryable FindCustomerLabels(DbContext ctx) =>
        ctx.Set<ShopCustomer>()
           .Select(c => new { CustomerId = c.CustomerId, Label = c.Name + " (" + c.Notes + ")" });
}
```

FILE: FindProductLineDescriptions.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindProductLineDescriptionsQuery
{
    private const string Sql = """
        SELECT p.ProductId AS ProductId,
               p.ProductName AS ProductName,
               (SELECT STRING_AGG(ol.Description, '; ') WITHIN GROUP (ORDER BY ol.LineNumber ASC)
                FROM {{schema}}.ShopOrderLines AS ol
                WHERE ol.ProductId = p.ProductId AND ol.Quantity > 2) AS Descriptions
        FROM {{schema}}.ShopProducts AS p
        WHERE p.UnitPrice > 20
        """;

    public static IQueryable<ProductLineDescriptionRow> FindProductLineDescriptions(DbContext ctx) =>
        ctx.Database.SqlQueryRaw<ProductLineDescriptionRow>(Sql);
}
```

FILE: FindParentSumByName.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindParentSumByNameQuery
{
    public static IQueryable FindParentSumByName(DbContext ctx) =>
        ctx.Set<ShopDepartment>()
           .GroupBy(d => d.Name)
           .Select(g => new { Name = g.Key, ParentSum = g.Sum(d => d.ParentDepartmentId) });
}
```

FILE: FindCustomersByLabel.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindCustomersByLabelQuery
{
    public static IQueryable FindCustomersByLabel(DbContext ctx) =>
        ctx.Set<ShopCustomer>()
           .Where(c => (c.Name + " " + c.Notes).Contains("e"))
           .Select(c => new { CustomerId = c.CustomerId, Name = c.Name });
}
```

FILE: FindAllocationNotes.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindAllocationNotesQuery
{
    private const string Sql = """
        SELECT a.CompanyId AS CompanyId,
               a.OrderId AS OrderId,
               a.LineNumber AS LineNumber,
               STRING_AGG(a.Notes, '; ') WITHIN GROUP (ORDER BY a.AllocationId ASC) AS Notes
        FROM {{schema}}.ShopOrderLineAllocations AS a
        GROUP BY a.CompanyId, a.OrderId, a.LineNumber
        """;

    public static IQueryable<AllocationNotesRow> FindAllocationNotes(DbContext ctx) =>
        ctx.Database.SqlQueryRaw<AllocationNotesRow>(Sql);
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

        return ctx.Set<ShopProduct>()
            .Where(p => p.ProductId >= links
                .Where(l => l.FromProductId == p.ProductId)
                .Sum(l => (int?)l.LinkId))
            .Select(p => new { ProductId = p.ProductId });
    }
}
```

FILE: FindDisplayNames.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindDisplayNamesQuery
{
    public static IQueryable FindDisplayNames(DbContext ctx) =>
        ctx.Set<ShopCustomer>()
           .Select(c => new { CustomerId = c.CustomerId, DisplayName = (c.Name + " (" + c.Notes + ")") ?? c.Name });
}
```

FILE: FindProductLineDescriptions.sql | SqlQuery
```sql
SELECT p.ProductId AS ProductId,
       p.ProductName AS ProductName,
       (SELECT STRING_AGG(ol.Description, '; ') WITHIN GROUP (ORDER BY ol.LineNumber ASC)
        FROM {{schema}}.ShopOrderLines AS ol
        WHERE ol.ProductId = p.ProductId AND ol.Quantity > 2) AS Descriptions
FROM {{schema}}.ShopProducts AS p
WHERE p.UnitPrice > 20
```

FILE: FindAllocationNotes.sql | SqlQuery
```sql
SELECT a.CompanyId AS CompanyId,
       a.OrderId AS OrderId,
       a.LineNumber AS LineNumber,
       STRING_AGG(a.Notes, '; ') WITHIN GROUP (ORDER BY a.AllocationId ASC) AS Notes
FROM {{schema}}.ShopOrderLineAllocations AS a
GROUP BY a.CompanyId, a.OrderId, a.LineNumber
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact model version not reliably known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The Java concat(...) is rendered by Hibernate on SQL Server as the T-SQL + operator, so a NULL argument makes the whole concatenation NULL. The C# translation uses + with the same behaviour. If Hibernate instead rendered CONCAT (NULL as empty string), FindCustomerLabels, FindCustomersByLabel and FindDisplayNames would differ on rows where Notes is NULL.",
    "listagg(... ) within group (order by ...) is rendered by Hibernate on SQL Server as STRING_AGG(...) WITHIN GROUP (ORDER BY ...); both aggregate ignore NULL inputs and return NULL for an empty or all-NULL group.",
    "Ordering ties: in FindProductLineDescriptions, LineNumber is unique only within (CompanyId, OrderId), and in FindAllocationNotes the order within a group is by AllocationId, which is unique within the group. Ties in FindProductLineDescriptions have no defined order in the source either; no secondary sort key was added.",
    "sum(Integer) in JPQL yields Long in Hibernate; the translation yields int? from SQL SUM. Values compare equal numerically; SUM is NULL when all inputs are NULL in both.",
    "FindProductsAtOrAboveLinkSum: the scalar subquery sum returns NULL when there are no links, and the comparison then excludes the row. EF Core's non-nullable Sum would wrap the result in COALESCE to 0, so the translation sums (int?)LinkId to keep the NULL.",
    "Where a LINQ query could not express the ordered string aggregate, the query is written as raw SQL through Database.SqlQueryRaw with [NotMapped] result classes (ProductLineDescriptionRow, AllocationNotesRow). The same SQL is stored in the matching .sql file and duplicated as a constant in the query file. The SQL has no trailing semicolon because EF Core wraps it in a subquery.",
    "The SQL-backed queries return IQueryable<T> over their result classes; the LINQ projections use anonymous types and return the non-generic IQueryable, as the rules allow.",
    "C# does not allow a method to share the name of its enclosing class, so each query class is named <QueryName>Query and the method keeps the JPQL query name.",
    "Java @IdClass classes (OrderLineId, OrderLineAllocationId) are not translated; their composite keys are declared with [PrimaryKey] on the entity classes.",
    "Java insertable=false / updatable=false on ShopDepartment.ParentDepartmentId cannot be expressed with data annotations; the scalar is mapped plainly and the navigation parent uses it as its foreign key. The translation performs no writes, so reads are unaffected.",
    "The Java field names are kept as C# property names; the navigation parent keeps its lowercase name.",
    "Key generation: ShopCustomer.CustomerId is an identity column; the other single keys are mapped with DatabaseGeneratedOption.None, which is what the Java mapping implies because no generation strategy is given.",
    "No MaxLength, column type or decimal precision is given in the input, so none is written. UnitPrice is decimal; precision does not affect the values read back.",
    "Nullability follows the Java declarations: Name, Sku, ProductName, Description and DepartmentName-like required text are non-nullable; Notes and Descriptions are nullable; int columns are non-nullable except ParentDepartmentId.",
    "Contains(\"e\") is translated by EF Core to LIKE N'%e%', the same predicate as the JPQL like '%e%', so case sensitivity follows the database collation in both cases.",
    "Schema placeholder {{schema}} is written in every table annotation and every SQL text, as the rules require.",
    "The source order and the translation both rely on the same database data; no test data was run."
  ]
}
```