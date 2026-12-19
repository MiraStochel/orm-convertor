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
[PrimaryKey("CompanyId", "OrderId", "LineNumber")]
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

[Table("ShopOrderLineAllocations", Schema = "{{schema}}")]
[PrimaryKey("CompanyId", "OrderId", "LineNumber", "AllocationId")]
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
    [MaxLength(32)]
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

    [ForeignKey("ParentDepartmentId")]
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

public static class FindCustomerLabelsQuery
{
    public static IQueryable FindCustomerLabels(DbContext ctx) =>
        ctx.Set<ShopCustomer>()
            .Select(c => new
            {
                CustomerId = c.CustomerId,
                Label = c.Name + " (" + (c.Notes ?? "") + ")"
            });
}
```

FILE: FindProductLineDescriptions.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindProductLineDescriptionsQuery
{
    public static IQueryable FindProductLineDescriptions(DbContext ctx) =>
        ctx.Database.SqlQueryRaw<FindProductLineDescriptionsRow>(
            @"SELECT p.ProductId AS ProductId, p.ProductName AS ProductName,
       (SELECT STRING_AGG(ol.Description, '; ') WITHIN GROUP (ORDER BY ol.LineNumber ASC)
        FROM [{{schema}}].[ShopOrderLines] ol
        WHERE ol.ProductId = p.ProductId AND ol.Quantity > 2) AS Descriptions
FROM [{{schema}}].[ShopProducts] p
WHERE p.UnitPrice > 20");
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
    public static IQueryable FindCustomersByLabel(DbContext ctx) =>
        ctx.Set<ShopCustomer>()
            .Where(c => EF.Functions.Like(c.Name + " " + (c.Notes ?? ""), "%e%"))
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
    public static IQueryable FindAllocationNotes(DbContext ctx) =>
        ctx.Database.SqlQueryRaw<FindAllocationNotesRow>(
            @"SELECT a.CompanyId AS CompanyId, a.OrderId AS OrderId, a.LineNumber AS LineNumber,
       STRING_AGG(a.Notes, '; ') WITHIN GROUP (ORDER BY a.AllocationId ASC) AS Notes
FROM [{{schema}}].[ShopOrderLineAllocations] a
GROUP BY a.CompanyId, a.OrderId, a.LineNumber");
}
```

FILE: FindProductsAtOrAboveLinkSum.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindProductsAtOrAboveLinkSumQuery
{
    public static IQueryable FindProductsAtOrAboveLinkSum(DbContext ctx) =>
        ctx.Set<ShopProduct>()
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
    public static IQueryable FindDisplayNames(DbContext ctx) =>
        ctx.Set<ShopCustomer>()
            .Select(c => new
            {
                CustomerId = c.CustomerId,
                DisplayName = (c.Name + " (" + (c.Notes ?? "") + ")") ?? c.Name
            });
}
```

FILE: FindProductLineDescriptions.sql | SqlQuery
```sql
SELECT p.ProductId AS ProductId, p.ProductName AS ProductName,
       (SELECT STRING_AGG(ol.Description, '; ') WITHIN GROUP (ORDER BY ol.LineNumber ASC)
        FROM [{{schema}}].[ShopOrderLines] ol
        WHERE ol.ProductId = p.ProductId AND ol.Quantity > 2) AS Descriptions
FROM [{{schema}}].[ShopProducts] p
WHERE p.UnitPrice > 20
```

FILE: FindAllocationNotes.sql | SqlQuery
```sql
SELECT a.CompanyId AS CompanyId, a.OrderId AS OrderId, a.LineNumber AS LineNumber,
       STRING_AGG(a.Notes, '; ') WITHIN GROUP (ORDER BY a.AllocationId ASC) AS Notes
FROM [{{schema}}].[ShopOrderLineAllocations] a
GROUP BY a.CompanyId, a.OrderId, a.LineNumber
```

REPORT:

```json
{
  "model": "Claude, a large language model by Anthropic (exact model version not stated here)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "concat(...) in the JPQL is taken to behave as the T-SQL CONCAT function on SQL Server (a NULL argument becomes an empty string). The C# translations therefore use (c.Notes ?? \"\") in FindCustomerLabels, FindCustomersByLabel and FindDisplayNames. If Hibernate rendered concat with the + operator instead, a NULL Notes would give a NULL label; the translation would then have to drop the ?? \"\" and the coalesce in FindDisplayNames would then fall back to c.Name.",
    "listagg(x, sep) within group (order by y) is taken to be rendered as STRING_AGG(x, sep) WITHIN GROUP (ORDER BY y). EF Core has no LINQ translation for it, so FindProductLineDescriptions and FindAllocationNotes are written as SQL through Database.SqlQueryRaw, each with a SqlQuery file and a [NotMapped] row class (entity-file role) whose properties carry the select aliases. The SQL carries no trailing semicolon because EF Core wraps raw SQL in a subquery.",
    "Within one product, the order of the STRING_AGG values in FindProductLineDescriptions is defined only by LineNumber; ties between lines of different orders with the same LineNumber are not ordered by the source query either, so their order may differ.",
    "sum(...) in JPQL returns a Long for Integer operands, so the C# translations cast to long? before Sum. With the nullable cast, an empty or all-NULL sum yields NULL, as in SQL. FindProductsAtOrAboveLinkSum therefore excludes products without links, as the SQL comparison with NULL does.",
    "The JPQL like in FindCustomersByLabel is translated with EF.Functions.Like using the same pattern; case and accent sensitivity follow the collation of the database column in both forms.",
    "All query methods return a non-generic IQueryable whose elements are anonymous types, except the two SqlQueryRaw queries, whose elements are the [NotMapped] row classes. The classes of the query files are the static wrapper classes only; names are suffixed with Query because a member may not share its enclosing class's name.",
    "No entity class is written for the table ShopOrders, because the input has no Java class for it and no query uses it. ShopOrderLine and ShopOrderLineAllocation carry no navigation properties, because the input declares none for them and the queries do not need them.",
    "ShopDepartment keeps the navigation parent (ForeignKey on ParentDepartmentId). The Java side marks ParentDepartmentId as insertable=false and updatable=false; the C# property is writable, since the caller builds the context and the queries do not write.",
    "Integer primary keys that are not IDENTITY in the database (all except ShopCustomers.CustomerId) carry DatabaseGenerated(None), because EF Core would otherwise treat an int key as generated. The composite keys use [PrimaryKey] with the property names; the Java IdClass classes are not translated, since EF Core needs no counterpart for them.",
    "Java Integer fields that map to NOT NULL columns become int; nullable columns become int? or string?. Java String fields with varchar(32) (Sku) carry TypeName varchar(32); nvarchar columns are left to the default string mapping with MaxLength. Java BigDecimal fields carry TypeName decimal(18,4).",
    "The literal {{schema}} appears in Table attributes, in the SQL of the raw queries and in the .sql files. It is replaced by the caller before compiling, as the rules require.",
    "The file content of each SqlQuery file is the same statement as the verbatim string literal of its query file."
  ]
}
```