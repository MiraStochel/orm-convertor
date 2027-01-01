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

FILE: ProductLineDescription.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[NotMapped]
public class ProductLineDescription
{
    public int ProductId { get; set; }

    public string ProductName { get; set; } = null!;

    public string? Descriptions { get; set; }
}
```

FILE: AllocationNote.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[NotMapped]
public class AllocationNote
{
    public int CompanyId { get; set; }

    public int OrderId { get; set; }

    public int LineNumber { get; set; }

    public string? Notes { get; set; }
}
```

FILE: CustomerLabel.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[NotMapped]
public class CustomerLabel
{
    public int CustomerId { get; set; }

    public string? Label { get; set; }
}
```

FILE: CustomerNameItem.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[NotMapped]
public class CustomerNameItem
{
    public int CustomerId { get; set; }

    public string Name { get; set; } = null!;
}
```

FILE: DisplayNameItem.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[NotMapped]
public class DisplayNameItem
{
    public int CustomerId { get; set; }

    public string? DisplayName { get; set; }
}
```

FILE: DepartmentParentSum.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[NotMapped]
public class DepartmentParentSum
{
    public string Name { get; set; } = null!;

    public long? ParentSum { get; set; }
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
        return ctx.Database.SqlQueryRaw<CustomerLabel>(
            """
            SELECT c.CustomerId AS CustomerId, c.Name + N' (' + c.Notes + N')' AS Label
            FROM [{{schema}}].[ShopCustomers] AS c
            """);
    }
}
```

FILE: FindCustomerLabels.sql | SqlQuery
```sql
SELECT c.CustomerId AS CustomerId, c.Name + N' (' + c.Notes + N')' AS Label
FROM [{{schema}}].[ShopCustomers] AS c
```

FILE: FindProductLineDescriptions.sql | SqlQuery
```sql
SELECT p.ProductId AS ProductId, p.ProductName AS ProductName,
       (SELECT STRING_AGG(ol.Description, '; ') WITHIN GROUP (ORDER BY ol.LineNumber ASC)
        FROM [{{schema}}].[ShopOrderLines] AS ol
        WHERE ol.ProductId = p.ProductId AND ol.Quantity > 2) AS Descriptions
FROM [{{schema}}].[ShopProducts] AS p
WHERE p.UnitPrice > 20
```

FILE: FindProductLineDescriptions.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindProductLineDescriptionsQuery
{
    public static IQueryable FindProductLineDescriptions(DbContext ctx)
    {
        return ctx.Database.SqlQueryRaw<ProductLineDescription>(
            """
            SELECT p.ProductId AS ProductId, p.ProductName AS ProductName,
                   (SELECT STRING_AGG(ol.Description, '; ') WITHIN GROUP (ORDER BY ol.LineNumber ASC)
                    FROM [{{schema}}].[ShopOrderLines] AS ol
                    WHERE ol.ProductId = p.ProductId AND ol.Quantity > 2) AS Descriptions
            FROM [{{schema}}].[ShopProducts] AS p
            WHERE p.UnitPrice > 20
            """);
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
        return ctx.Database.SqlQueryRaw<DepartmentParentSum>(
            """
            SELECT d.Name AS Name, SUM(CAST(d.ParentDepartmentId AS bigint)) AS ParentSum
            FROM [{{schema}}].[ShopDepartments] AS d
            GROUP BY d.Name
            """);
    }
}
```

FILE: FindParentSumByName.sql | SqlQuery
```sql
SELECT d.Name AS Name, SUM(CAST(d.ParentDepartmentId AS bigint)) AS ParentSum
FROM [{{schema}}].[ShopDepartments] AS d
GROUP BY d.Name
```

FILE: FindCustomersByLabel.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindCustomersByLabelQuery
{
    public static IQueryable FindCustomersByLabel(DbContext ctx)
    {
        return ctx.Database.SqlQueryRaw<CustomerNameItem>(
            """
            SELECT c.CustomerId AS CustomerId, c.Name AS Name
            FROM [{{schema}}].[ShopCustomers] AS c
            WHERE c.Name + N' ' + c.Notes LIKE N'%e%'
            """);
    }
}
```

FILE: FindCustomersByLabel.sql | SqlQuery
```sql
SELECT c.CustomerId AS CustomerId, c.Name AS Name
FROM [{{schema}}].[ShopCustomers] AS c
WHERE c.Name + N' ' + c.Notes LIKE N'%e%'
```

FILE: FindAllocationNotes.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindAllocationNotesQuery
{
    public static IQueryable FindAllocationNotes(DbContext ctx)
    {
        return ctx.Database.SqlQueryRaw<AllocationNote>(
            """
            SELECT a.CompanyId AS CompanyId, a.OrderId AS OrderId, a.LineNumber AS LineNumber,
                   STRING_AGG(a.Notes, '; ') WITHIN GROUP (ORDER BY a.AllocationId ASC) AS Notes
            FROM [{{schema}}].[ShopOrderLineAllocations] AS a
            GROUP BY a.CompanyId, a.OrderId, a.LineNumber
            """);
    }
}
```

FILE: FindAllocationNotes.sql | SqlQuery
```sql
SELECT a.CompanyId AS CompanyId, a.OrderId AS OrderId, a.LineNumber AS LineNumber,
       STRING_AGG(a.Notes, '; ') WITHIN GROUP (ORDER BY a.AllocationId ASC) AS Notes
FROM [{{schema}}].[ShopOrderLineAllocations] AS a
GROUP BY a.CompanyId, a.OrderId, a.LineNumber
```

FILE: FindProductsAtOrAboveLinkSum.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindProductsAtOrAboveLinkSumQuery
{
    public static IQueryable FindProductsAtOrAboveLinkSum(DbContext ctx)
    {
        return ctx.Database.SqlQueryRaw<int>(
            """
            SELECT p.ProductId AS ProductId
            FROM [{{schema}}].[ShopProducts] AS p
            WHERE p.ProductId >= (SELECT SUM(l.LinkId) FROM [{{schema}}].[ShopProductLinks] AS l WHERE l.FromProductId = p.ProductId)
            """);
    }
}
```

FILE: FindProductsAtOrAboveLinkSum.sql | SqlQuery
```sql
SELECT p.ProductId AS ProductId
FROM [{{schema}}].[ShopProducts] AS p
WHERE p.ProductId >= (SELECT SUM(l.LinkId) FROM [{{schema}}].[ShopProductLinks] AS l WHERE l.FromProductId = p.ProductId)
```

FILE: FindDisplayNames.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindDisplayNamesQuery
{
    public static IQueryable FindDisplayNames(DbContext ctx)
    {
        return ctx.Database.SqlQueryRaw<DisplayNameItem>(
            """
            SELECT c.CustomerId AS CustomerId, COALESCE(c.Name + N' (' + c.Notes + N')', c.Name) AS DisplayName
            FROM [{{schema}}].[ShopCustomers] AS c
            """);
    }
}
```

FILE: FindDisplayNames.sql | SqlQuery
```sql
SELECT c.CustomerId AS CustomerId, COALESCE(c.Name + N' (' + c.Notes + N')', c.Name) AS DisplayName
FROM [{{schema}}].[ShopCustomers] AS c
```

REPORT:
```json
{
  "model": "Claude (Anthropic large language model; exact version not stated by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Hibernate concat on SQL Server is tested as the + operator (NULL argument makes the result NULL), as CONCAT_NULL_YIELDS_NULL is on in the environment.",
    "listagg is mapped to STRING_AGG ... WITHIN GROUP on SQL Server 2022.",
    "sum over an integer argument is mapped to a 64-bit result (SUM of a CAST to bigint), following the Java Long result type.",
    "The aggregate queries are written as SqlQueryRaw because LINQ Sum over an empty or all-null group is coalesced to zero by EF Core and string_agg is not translated by EF Core 10.",
    "No ORDER BY is added to any query because the source queries have none.",
    "ShopDepartment.ParentDepartmentId is mapped as a normal column; the Java insertable/updatable=false flags are not reproduced because the queries only read.",
    "No entity is written for table ShopOrders, since the input has no entity for it."
  ]
}
```