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

    [Column("Name")]
    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = null!;

    [Column("Notes")]
    [MaxLength(400)]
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

    [Column("Description")]
    [Required]
    [MaxLength(200)]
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
    [MaxLength(400)]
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

    [Column("ProductName")]
    [Required]
    [MaxLength(100)]
    public string ProductName { get; set; } = null!;

    [Column("Sku", TypeName = "varchar(32)")]
    [Required]
    [MaxLength(32)]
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

    [Column("Name")]
    [Required]
    [MaxLength(100)]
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

public static class FindCustomerLabels
{
    public static IQueryable FindCustomerLabelsQuery(DbContext ctx)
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

public static class FindProductLineDescriptions
{
    public class Row
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = null!;
        public string? Descriptions { get; set; }
    }

    public static IQueryable<Row> FindProductLineDescriptionsQuery(DbContext ctx)
    {
        return ctx.Database.SqlQueryRaw<Row>(
            @"SELECT p.[ProductId] AS [ProductId], p.[ProductName] AS [ProductName],
       (SELECT STRING_AGG(CAST(ol.[Description] AS nvarchar(max)), N'; ') WITHIN GROUP (ORDER BY ol.[LineNumber] ASC)
        FROM [{{schema}}].[ShopOrderLines] ol
        WHERE ol.[ProductId] = p.[ProductId] AND ol.[Quantity] > 2) AS [Descriptions]
FROM [{{schema}}].[ShopProducts] p
WHERE p.[UnitPrice] > 20");
    }
}
```

FILE: FindProductLineDescriptions.sql | SqlQuery
```sql
SELECT p.[ProductId] AS [ProductId], p.[ProductName] AS [ProductName],
       (SELECT STRING_AGG(CAST(ol.[Description] AS nvarchar(max)), N'; ') WITHIN GROUP (ORDER BY ol.[LineNumber] ASC)
        FROM [{{schema}}].[ShopOrderLines] ol
        WHERE ol.[ProductId] = p.[ProductId] AND ol.[Quantity] > 2) AS [Descriptions]
FROM [{{schema}}].[ShopProducts] p
WHERE p.[UnitPrice] > 20
```

FILE: FindParentSumByName.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindParentSumByName
{
    public static IQueryable FindParentSumByNameQuery(DbContext ctx)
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

public static class FindCustomersByLabel
{
    public static IQueryable FindCustomersByLabelQuery(DbContext ctx)
    {
        return ctx.Set<ShopCustomer>()
            .Where(c => (c.Name + " " + (c.Notes ?? "")).Contains("e"))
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

public static class FindAllocationNotes
{
    public class Row
    {
        public int CompanyId { get; set; }
        public int OrderId { get; set; }
        public int LineNumber { get; set; }
        public string? Notes { get; set; }
    }

    public static IQueryable<Row> FindAllocationNotesQuery(DbContext ctx)
    {
        return ctx.Database.SqlQueryRaw<Row>(
            @"SELECT a.[CompanyId] AS [CompanyId], a.[OrderId] AS [OrderId], a.[LineNumber] AS [LineNumber],
       STRING_AGG(CAST(a.[Notes] AS nvarchar(max)), N'; ') WITHIN GROUP (ORDER BY a.[AllocationId] ASC) AS [Notes]
FROM [{{schema}}].[ShopOrderLineAllocations] a
GROUP BY a.[CompanyId], a.[OrderId], a.[LineNumber]");
    }
}
```

FILE: FindAllocationNotes.sql | SqlQuery
```sql
SELECT a.[CompanyId] AS [CompanyId], a.[OrderId] AS [OrderId], a.[LineNumber] AS [LineNumber],
       STRING_AGG(CAST(a.[Notes] AS nvarchar(max)), N'; ') WITHIN GROUP (ORDER BY a.[AllocationId] ASC) AS [Notes]
FROM [{{schema}}].[ShopOrderLineAllocations] a
GROUP BY a.[CompanyId], a.[OrderId], a.[LineNumber]
```

FILE: FindProductsAtOrAboveLinkSum.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindProductsAtOrAboveLinkSum
{
    public static IQueryable FindProductsAtOrAboveLinkSumQuery(DbContext ctx)
    {
        var links = ctx.Set<ShopProductLink>();
        return ctx.Set<ShopProduct>()
            .Where(p => p.ProductId >= links
                .Where(l => l.FromProductId == p.ProductId)
                .Sum(l => (long?)l.LinkId))
            .Select(p => new { ProductId = p.ProductId });
    }
}
```

FILE: FindDisplayNames.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindDisplayNames
{
    public static IQueryable FindDisplayNamesQuery(DbContext ctx)
    {
        return ctx.Set<ShopCustomer>()
            .Select(c => new
            {
                CustomerId = c.CustomerId,
                DisplayName = c.Name + " (" + (c.Notes ?? "") + ")"
            });
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic), model family Claude; exact version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Hibernate 7 renders JPQL concat() on SQL Server as the T-SQL CONCAT function, which treats NULL as an empty string. The EF queries therefore replace a nullable operand with (x ?? \"\") instead of letting a NULL propagate through +. If Hibernate actually used the + operator, FindCustomerLabels, FindCustomersByLabel and FindDisplayNames would differ for customers with NULL Notes.",
    "listagg ... within group is rendered by Hibernate as STRING_AGG ... WITHIN GROUP (ORDER BY ...). EF Core cannot express the ordered STRING_AGG in LINQ, so FindProductLineDescriptions and FindAllocationNotes use SqlQueryRaw with a nested public Row class and a matching .sql file. The aggregated argument is cast to nvarchar(max) to avoid overflow and to keep Unicode. STRING_AGG skips NULL values, as in the source query.",
    "sum() over an Integer returns a Long in JPQL, so the EF code sums as (long?) to keep the type. It also keeps NULL, not 0, when there are no non-null values, as JPQL does. In FindProductsAtOrAboveLinkSum a product without links gets a NULL sum and is excluded, as in the source.",
    "ShopOrders is in the database but has no input entity, so no ShopOrder class was created. Foreign keys with no navigation in the input (ProductId, FromProductId, ToProductId and so on) are mapped as plain scalar columns.",
    "ShopDepartment keeps the Java property name 'parent' (lower case) and maps it as a self-referencing navigation with [ForeignKey(nameof(ParentDepartmentId))]. ParentDepartmentId is an int?.",
    "The Java IdClass helper classes are not needed in EF. Composite keys use [PrimaryKey]. DatabaseGenerated(None) is set on non-identity keys. Decimal columns carry TypeName decimal(18,4) and Sku carries varchar(32).",
    "Query methods are named after the query with a 'Query' suffix (for example FindCustomerLabelsQuery), because a method cannot share its name with its enclosing class. Each class is named after the source file. Projections use anonymous types whose members carry the aliases of the select list.",
    "In FindProductsAtOrAboveLinkSum, ProductId (int) is compared with a long? sum. The lifted comparison translates to plain SQL >= and is false or unknown for NULL, which matches the source.",
    "The {{schema}} placeholder is written in every Table attribute and in all raw SQL text, both in the .cs files and in the .sql files. No tools, sources or extra context were used."
  ]
}
```