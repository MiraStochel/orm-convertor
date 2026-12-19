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
    public int CustomerId { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(400)]
    public string? Notes { get; set; }
}
```

FILE: ShopOrder.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop;

[Table("ShopOrders", Schema = "{{schema}}")]
[PrimaryKey("CompanyId", "OrderId")]
public class ShopOrder
{
    public int CompanyId { get; set; }

    public int OrderId { get; set; }

    public int CustomerId { get; set; }

    [Column(TypeName = "datetime2(3)")]
    public DateTime PlacedAt { get; set; }

    public bool IsCancelled { get; set; }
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
    public int CompanyId { get; set; }

    public int OrderId { get; set; }

    public int LineNumber { get; set; }

    public int ProductId { get; set; }

    [Required]
    [MaxLength(200)]
    public string Description { get; set; } = string.Empty;

    public int Quantity { get; set; }

    [Column(TypeName = "decimal(18,4)")]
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
    public int CompanyId { get; set; }

    public int OrderId { get; set; }

    public int LineNumber { get; set; }

    public int AllocationId { get; set; }

    public int AllocatedQuantity { get; set; }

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
    public int ProductId { get; set; }

    [Required]
    [MaxLength(100)]
    public string ProductName { get; set; } = string.Empty;

    [Required]
    [MaxLength(32)]
    [Column(TypeName = "varchar(32)")]
    public string Sku { get; set; } = string.Empty;

    [Column(TypeName = "decimal(18,4)")]
    public decimal UnitPrice { get; set; }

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
    public int DepartmentId { get; set; }

    public int? ParentDepartmentId { get; set; }

    [Required]
    [MaxLength(100)]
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
    public int LinkId { get; set; }

    public int FromProductId { get; set; }

    public int ToProductId { get; set; }
}
```

FILE: FindGroupingByAnExpression.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindGroupingByAnExpressionQuery
{
    public static IQueryable FindGroupingByAnExpression(DbContext ctx)
    {
        return ctx.Set<ShopOrder>()
            .Where(o => o.CustomerId > 0)
            .GroupBy(o => new
            {
                PlacedYear = o.PlacedAt.Year,
                o.CompanyId,
                KeyAccount = o.CustomerId == 1 ? 1 : 0
            })
            .Select(g => new
            {
                PlacedYear = g.Key.PlacedYear,
                CompanyId = g.Key.CompanyId,
                KeyAccount = g.Key.KeyAccount,
                OrderCount = g.Count()
            });
    }
}
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact version not stated; not verified by me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "ShopMapper.xml only declares resultMaps and no statements, so it yields no query file; its id/result mappings are expressed as [Key], [PrimaryKey] and property/column names of the entity classes.",
    "The table and column names are the ones in the given CREATE TABLE statements; the schema placeholder {{schema}} is written in every [Table] attribute.",
    "Java Integer and int map to int, Java boolean to bool, LocalDateTime to DateTime with column type datetime2(3), BigDecimal to decimal with column type decimal(18,4), and String to string.",
    "Nullable SQL columns (ShopCustomers.Notes, ShopOrderLineAllocations.Notes, ShopDepartments.ParentDepartmentId) map to nullable C# types; NOT NULL columns map to non-nullable types, with [Required] on NOT NULL strings.",
    "Non-identity primary keys (ShopProducts, ShopDepartments, ShopProductLinks) are marked DatabaseGenerated None; ShopCustomers.CustomerId is marked Identity, matching IDENTITY(1,1).",
    "Composite keys are declared with the [PrimaryKey] attribute on the class using the property names, in the order of the SQL primary key constraints.",
    "Foreign keys are not mapped as navigation properties; the queries need only scalar columns, so no navigations or foreign-key attributes were added.",
    "Sku is mapped with column type varchar(32) so that EF Core does not use nvarchar for it.",
    "Name and Description use string.Empty as a non-null default for reference properties; EF Core overwrites these on load.",
    "The source query has no parameters, so the method takes only DbContext ctx.",
    "The MyBatis query is translated as LINQ with GroupBy, not as FromSqlRaw/SqlQueryRaw, so no SqlQuery file was written. YEAR(PlacedAt) is translated from DateTime.Year and the CASE expression from a conditional expression; both are expected to produce the same SQL Server results.",
    "The method returns the non-generic IQueryable named in the form specification, with an anonymous projection type carrying PlacedYear, CompanyId, KeyAccount and OrderCount. The class holding the method is named FindGroupingByAnExpressionQuery, because a member cannot share the name of its enclosing type.",
    "The MyBatis resultType ShopOrder does not declare PlacedYear, KeyAccount or OrderCount; the comparison uses the four fields in the order given in the task, with COUNT(*) as an int.",
    "Row order is not compared, so the query does not add an OrderBy."
  ]
}
```