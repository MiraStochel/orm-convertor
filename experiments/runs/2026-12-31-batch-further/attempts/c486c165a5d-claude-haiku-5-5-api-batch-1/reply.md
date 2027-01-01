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
    public string Name { get; set; } = string.Empty;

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
    [Column("CompanyId")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int CompanyId { get; set; }

    [Column("OrderId")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int OrderId { get; set; }

    [Column("LineNumber")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int LineNumber { get; set; }

    [Required]
    [Column("ProductId")]
    public int ProductId { get; set; }

    [Required]
    [MaxLength(200)]
    [Column("Description")]
    public string Description { get; set; } = string.Empty;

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
    public string ProductName { get; set; } = string.Empty;

    [Required]
    [MaxLength(32)]
    [Column("Sku", TypeName = "varchar(32)")]
    public string Sku { get; set; } = string.Empty;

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
    public string Name { get; set; } = string.Empty;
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
        return ctx.Set<ShopCustomer>()
            .Select(c => new
            {
                CustomerId = c.CustomerId,
                Label = c.Name + " (" + (c.Notes ?? "") + ")"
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
    public const string Sql = """
        SELECT p.[ProductId] AS [ProductId],
               p.[ProductName] AS [ProductName],
               (SELECT STRING_AGG(ol.[Description], N'; ') WITHIN GROUP (ORDER BY ol.[LineNumber] ASC)
                  FROM [{{schema}}].[ShopOrderLines] AS ol
                 WHERE ol.[ProductId] = p.[ProductId]
                   AND ol.[Quantity] > 2) AS [Descriptions]
          FROM [{{schema}}].[ShopProducts] AS p
         WHERE p.[UnitPrice] > 20
        """;

    public static IQueryable FindProductLineDescriptions(DbContext ctx)
    {
        return ctx.Database.SqlQueryRaw<ProductLineRow>(Sql);
    }

    public class ProductLineRow
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string? Descriptions { get; set; }
    }
}
```

FILE: FindProductLineDescriptions.sql | SqlQuery
```sql
SELECT p.[ProductId] AS [ProductId],
       p.[ProductName] AS [ProductName],
       (SELECT STRING_AGG(ol.[Description], N'; ') WITHIN GROUP (ORDER BY ol.[LineNumber] ASC)
          FROM [{{schema}}].[ShopOrderLines] AS ol
         WHERE ol.[ProductId] = p.[ProductId]
           AND ol.[Quantity] > 2) AS [Descriptions]
  FROM [{{schema}}].[ShopProducts] AS p
 WHERE p.[UnitPrice] > 20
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

FILE: FindCustomersByLabel.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindCustomersByLabelQuery
{
    public static IQueryable FindCustomersByLabel(DbContext ctx)
    {
        return ctx.Set<ShopCustomer>()
            .Where(c => EF.Functions.Like(c.Name + " " + (c.Notes ?? ""), "%e%"))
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
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindAllocationNotesQuery
{
    public const string Sql = """
        SELECT a.[CompanyId] AS [CompanyId],
               a.[OrderId] AS [OrderId],
               a.[LineNumber] AS [LineNumber],
               STRING_AGG(a.[Notes], N'; ') WITHIN GROUP (ORDER BY a.[AllocationId] ASC) AS [Notes]
          FROM [{{schema}}].[ShopOrderLineAllocations] AS a
         GROUP BY a.[CompanyId], a.[OrderId], a.[LineNumber]
        """;

    public static IQueryable FindAllocationNotes(DbContext ctx)
    {
        return ctx.Database.SqlQueryRaw<AllocationNotesRow>(Sql);
    }

    public class AllocationNotesRow
    {
        public int CompanyId { get; set; }
        public int OrderId { get; set; }
        public int LineNumber { get; set; }
        public string? Notes { get; set; }
    }
}
```

FILE: FindAllocationNotes.sql | SqlQuery
```sql
SELECT a.[CompanyId] AS [CompanyId],
       a.[OrderId] AS [OrderId],
       a.[LineNumber] AS [LineNumber],
       STRING_AGG(a.[Notes], N'; ') WITHIN GROUP (ORDER BY a.[AllocationId] ASC) AS [Notes]
  FROM [{{schema}}].[ShopOrderLineAllocations] AS a
 GROUP BY a.[CompanyId], a.[OrderId], a.[LineNumber]
```

FILE: FindProductsAtOrAboveLinkSum.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindProductsAtOrAboveLinkSumQuery
{
    public static IQueryable FindProductsAtOrAboveLinkSum(DbContext ctx)
    {
        var links = ctx.Set<ShopProductLink>();

        return ctx.Set<ShopProduct>()
            .Where(p => p.ProductId >= links
                .Where(l => l.FromProductId == p.ProductId)
                .Sum(l => (long?)l.LinkId))
            .Select(p => p.ProductId);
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
        return ctx.Set<ShopCustomer>()
            .Select(c => new
            {
                CustomerId = c.CustomerId,
                DisplayName = (c.Name + " (" + (c.Notes ?? "") + ")") ?? c.Name
            });
    }
}
```

REPORT:
```json
{
  "model": "Claude (Anthropic large language model; exact version not stated)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "concat in the source JPQL is rendered as the SQL Server CONCAT function, so a NULL argument contributes an empty string; the translation writes ?? \"\" (COALESCE) around Notes to reproduce this. If Hibernate rendered concat with the + operator, Label, DisplayName and the LIKE filter in FindCustomersByLabel would differ for customers with NULL Notes.",
    "FindDisplayNames: the coalesce with c.Name is kept although the concatenation can never be NULL under CONCAT semantics, so it has no effect.",
    "listagg(...) within group (order by ...) is rendered as STRING_AGG(...) WITHIN GROUP (ORDER BY ...): NULL values are skipped, and a group with no non-NULL value yields NULL.",
    "EF Core 10 cannot translate an ordered string aggregate in LINQ (the documentation excerpt places WITHIN GROUP support in EF Core 11), so FindProductLineDescriptions and FindAllocationNotes use SqlQueryRaw with the T-SQL given in the matching .sql file, duplicated as a constant in the .cs file.",
    "The row types of the two raw SQL queries are public nested classes in the query classes, not entity types, and they are not registered. The translation relies on SqlQueryRaw<T> accepting an unmapped type whose properties are matched by column name.",
    "FindProductLineDescriptions orders the descriptions by LineNumber only. LineNumber is not unique across orders (ShopOrderLines key is CompanyId, OrderId, LineNumber), so the order among equal LineNumber values is undefined in both the source and the translation.",
    "SUM over an Integer column in the source yields Long; the translation casts to long? so that SUM is computed as bigint and the result is nullable. This gives NULL, not 0, when a SUM has no rows, which keeps the comparison in FindProductsAtOrAboveLinkSum false for products without links, as in the source.",
    "There is no Java entity for ShopOrders, so that table is not mapped. ShopOrderLine and ShopOrderLineAllocation have no navigation to it, so no relationship to it is needed for the queries.",
    "The nested IdClass classes OrderLineId and OrderLineAllocationId are not translated: EF Core takes the composite keys from [PrimaryKey] on the entity classes.",
    "The key columns of the tables other than ShopCustomers are marked DatabaseGenerated None, because EF Core would otherwise treat a single integer key as identity. ShopCustomers.CustomerId is Identity, as in the source.",
    "Java Integer is mapped to int for NOT NULL columns and to int? for nullable ones. Java String is mapped to string with MaxLength from the column length, and BigDecimal to decimal(18,4). ShopProduct.Sku is varchar(32) through TypeName, so its comparisons keep varchar semantics.",
    "The ShopDepartment.parent navigation is mapped to ParentDepartmentId through ForeignKey, and there is no inverse collection, as in the source. The navigation-less foreign keys in the other entities do not match the conventions for relationship discovery.",
    "Each query class is named <QueryName>Query, because a class cannot share the name of its method. Each method returns the non-generic IQueryable; projections are anonymous types whose members are the select aliases, and the single-column query returns int values.",
    "A query that has no ORDER BY in the source has none in the translation, and the rows are compared as the caller compares them.",
    "The {{schema}} placeholder is written in every table annotation and in every SQL text."
  ]
}
```