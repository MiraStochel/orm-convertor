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

    [Required]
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
    [MaxLength(32)]
    [Column("Sku", TypeName = "varchar(32)")]
    public string Sku { get; set; } = null!;

    [Required]
    [Column("UnitPrice", TypeName = "decimal(18,4)")]
    public decimal UnitPrice { get; set; }

    [Required]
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

    [Required]
    [Column("FromProductId")]
    public int FromProductId { get; set; }

    [Required]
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
        => ctx.Set<ShopCustomer>()
            .Select(c => new
            {
                CustomerId = c.CustomerId,
                Label = c.Name + " (" + c.Notes + ")"
            });
}
```

FILE: FindProductLineDescriptions.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindProductLineDescriptionsQuery
{
    public sealed class Row
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = null!;
        public string? Descriptions { get; set; }
    }

    private const string Sql = """
        SELECT p.ProductId AS ProductId,
               p.ProductName AS ProductName,
               (SELECT STRING_AGG(ol.Description, N'; ') WITHIN GROUP (ORDER BY ol.LineNumber ASC, ol.CompanyId ASC, ol.OrderId ASC)
                  FROM [{{schema}}].[ShopOrderLines] AS ol
                 WHERE ol.ProductId = p.ProductId
                   AND ol.Quantity > 2) AS Descriptions
          FROM [{{schema}}].[ShopProducts] AS p
         WHERE p.UnitPrice > 20
        """;

    public static IQueryable FindProductLineDescriptions(DbContext ctx)
        => ctx.Database.SqlQueryRaw<Row>(Sql);
}
```

FILE: FindParentSumByName.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindParentSumByNameQuery
{
    public static IQueryable FindParentSumByName(DbContext ctx)
        => ctx.Set<ShopDepartment>()
            .GroupBy(d => d.Name)
            .Select(g => new
            {
                Name = g.Key,
                ParentSum = g.Sum(d => (long?)d.ParentDepartmentId)
            });
}
```

FILE: FindCustomersByLabel.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindCustomersByLabelQuery
{
    public static IQueryable FindCustomersByLabel(DbContext ctx)
        => ctx.Set<ShopCustomer>()
            .Where(c => EF.Functions.Like(c.Name + " " + c.Notes, "%e%"))
            .Select(c => new
            {
                CustomerId = c.CustomerId,
                Name = c.Name
            });
}
```

FILE: FindAllocationNotes.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindAllocationNotesQuery
{
    public sealed class Row
    {
        public int CompanyId { get; set; }
        public int OrderId { get; set; }
        public int LineNumber { get; set; }
        public string? Notes { get; set; }
    }

    private const string Sql = """
        SELECT a.CompanyId AS CompanyId,
               a.OrderId AS OrderId,
               a.LineNumber AS LineNumber,
               STRING_AGG(a.Notes, N'; ') WITHIN GROUP (ORDER BY a.AllocationId ASC) AS Notes
          FROM [{{schema}}].[ShopOrderLineAllocations] AS a
         GROUP BY a.CompanyId, a.OrderId, a.LineNumber
        """;

    public static IQueryable FindAllocationNotes(DbContext ctx)
        => ctx.Database.SqlQueryRaw<Row>(Sql);
}
```

FILE: FindProductsAtOrAboveLinkSum.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindProductsAtOrAboveLinkSumQuery
{
    public static IQueryable FindProductsAtOrAboveLinkSum(DbContext ctx)
        => ctx.Set<ShopProduct>()
            .Where(p => p.ProductId >= ctx.Set<ShopProductLink>()
                .Where(l => l.FromProductId == p.ProductId)
                .Sum(l => (long?)l.LinkId))
            .Select(p => new
            {
                ProductId = p.ProductId
            });
}
```

FILE: FindDisplayNames.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindDisplayNamesQuery
{
    public static IQueryable FindDisplayNames(DbContext ctx)
        => ctx.Set<ShopCustomer>()
            .Select(c => new
            {
                CustomerId = c.CustomerId,
                DisplayName = (c.Name + " (" + c.Notes + ")") ?? c.Name
            });
}
```

FILE: FindProductLineDescriptions.sql | SqlQuery
```sql
SELECT p.ProductId AS ProductId,
       p.ProductName AS ProductName,
       (SELECT STRING_AGG(ol.Description, N'; ') WITHIN GROUP (ORDER BY ol.LineNumber ASC, ol.CompanyId ASC, ol.OrderId ASC)
          FROM [{{schema}}].[ShopOrderLines] AS ol
         WHERE ol.ProductId = p.ProductId
           AND ol.Quantity > 2) AS Descriptions
  FROM [{{schema}}].[ShopProducts] AS p
 WHERE p.UnitPrice > 20
```

FILE: FindAllocationNotes.sql | SqlQuery
```sql
SELECT a.CompanyId AS CompanyId,
       a.OrderId AS OrderId,
       a.LineNumber AS LineNumber,
       STRING_AGG(a.Notes, N'; ') WITHIN GROUP (ORDER BY a.AllocationId ASC) AS Notes
  FROM [{{schema}}].[ShopOrderLineAllocations] AS a
 GROUP BY a.CompanyId, a.OrderId, a.LineNumber
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact version not stated in my context)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Hibernate renders the JPQL concat(...) on SQL Server as a null-propagating '+' chain, so concat yields NULL when any argument is NULL. Under this assumption FindCustomerLabels.Label and FindDisplayNames.DisplayName are NULL when Notes is NULL, and FindCustomersByLabel excludes customers with NULL Notes. EF Core's string '+' on SQL Server is null-propagating too.",
    "Hibernate returns sum(Integer) as Long; the LINQ sums cast to long? to match that type. Values are compared numerically.",
    "listagg(...) within group(...) is rendered by Hibernate as STRING_AGG ... WITHIN GROUP on SQL Server; both aggregates ignore NULL inputs and return NULL for an empty set.",
    "FindProductLineDescriptions adds CompanyId and OrderId as tie-breakers after LineNumber in the STRING_AGG ordering, because LineNumber alone is not unique across orders and the JPQL order would be undefined for ties. This is a deliberate deviation for determinism.",
    "EF Core cannot express an ordered string aggregate (STRING_AGG WITHIN GROUP) in LINQ, so FindProductLineDescriptions and FindAllocationNotes are written as SQL through Database.SqlQueryRaw<T>, with the SQL also given as .sql files. Their result rows use a public nested Row class inside the static query class; it is not an entity type and is not registered.",
    "Projection queries return the non-generic IQueryable type, as the form allows; anonymous-type members carry the JPQL aliases.",
    "Query class names carry the suffix 'Query' (for example FindCustomerLabelsQuery) because a member cannot have the same name as its enclosing class; the method names equal the query names.",
    "The non-identity primary keys of ShopProducts, ShopDepartments and ShopProductLinks are marked DatabaseGenerated None. ShopCustomers.CustomerId is Identity, as in the input. Composite keys use [PrimaryKey], replacing the Java IdClass; the nested OrderLineId and OrderLineAllocationId classes are not translated because they are key helpers and not entities.",
    "ShopDepartment.ParentDepartmentId is mapped as an ordinary nullable column, and the parent navigation is set up with [ForeignKey] instead of the Java read-only column and insertable/updatable flags. ShopDepartment.parent keeps its lowercase name from the input.",
    "The input has no entity for ShopOrders, so no entity is added for that table; ShopOrderLine carries no navigation to it.",
    "decimal(18,4) and varchar(32) for Sku are set with TypeName so that the mapping matches the table definitions.",
    "Non-nullable string properties are initialised with null! and the nullable Notes/Description-type columns use string?, following nullable reference type rules.",
    "No outer ordering is imposed on any query, because the source queries have none; row order is therefore not guaranteed to match.",
    "The SQL in FindProductLineDescriptions and FindAllocationNotes has no trailing semicolon, so EF Core can wrap it when further composition is applied.",
    "The entity classes are not private-field based as in Java; properties are public with the input's names."
  ]
}
```