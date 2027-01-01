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

FILE: ShopOrder.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop;

[PrimaryKey(nameof(CompanyId), nameof(OrderId))]
[Table("ShopOrders", Schema = "{{schema}}")]
public class ShopOrder
{
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("CompanyId")]
    public int CompanyId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("OrderId")]
    public int OrderId { get; set; }

    [Column("CustomerId")]
    public int CustomerId { get; set; }

    [Column("PlacedAt", TypeName = "datetime2(3)")]
    public DateTime PlacedAt { get; set; }

    [Column("IsCancelled")]
    public bool IsCancelled { get; set; }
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

FILE: FindResult.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindResultQueries
{
    public sealed class FindResultRow
    {
        public int Lines { get; set; }

        public int? Quantity { get; set; }
    }

    private const string Sql = """
        SELECT COUNT(*) AS [Lines], SUM([ol].[Quantity]) AS [Quantity]
        FROM [{{schema}}].[ShopOrderLines] AS [ol]
        WHERE [ol].[Quantity] > 5
        """;

    public static IQueryable FindResult(DbContext ctx)
    {
        return ctx.Database.SqlQueryRaw<FindResultRow>(Sql);
    }
}
```

FILE: FindResult.sql | SqlQuery
```sql
SELECT COUNT(*) AS [Lines], SUM([ol].[Quantity]) AS [Quantity]
FROM [{{schema}}].[ShopOrderLines] AS [ol]
WHERE [ol].[Quantity] > 5;
```

REPORT:

```json
{
  "model": "Claude (Anthropic large language model); exact model version not stated in this conversation",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "FindResult is written as SQL through SqlQueryRaw, because the JPQL aggregate without GROUP BY always returns exactly one row (0 and NULL on an empty match), which a LINQ GroupBy would not reproduce; the same SQL text is kept in FindResult.sql and inlined in FindResult.cs.",
    "The Sum is typed int? so that an empty match yields NULL, as SQL SUM does; Lines is int as COUNT(*) returns int.",
    "The method returns the non-generic IQueryable, as the rules specify for projections; the result class FindResultRow is nested in the query file, so it is not an entity type.",
    "The static class is named FindResultQueries because a member cannot have the same name as its enclosing type.",
    "Every non-identity primary key carries DatabaseGenerated(None), because EF Core would otherwise treat integer keys as identity columns; ShopCustomer.CustomerId is IDENTITY as in the source.",
    "Composite keys are declared with [PrimaryKey] on the class, in the key order of the source @IdClass classes.",
    "The source has no navigation properties, so none are written; foreign keys exist in the database but are not mapped as EF Core relationships. Scalar FK columns such as CustomerId, ProductId and ParentDepartmentId are mapped as plain properties.",
    "Java Integer columns declared NOT NULL map to int, nullable columns to int? or string?; Java String non-null properties map to string with Required and MaxLength matching the NVARCHAR length.",
    "VARCHAR(32) Sku is mapped with TypeName varchar(32) and MaxLength(32); DECIMAL(18,4) columns use TypeName decimal(18,4); DATETIME2(3) PlacedAt uses TypeName datetime2(3).",
    "The namespace Shop is taken from the Java package Shop; the schema {{schema}} is written in every Table attribute and SQL text.",
    "The JPQL count(ol) is translated as COUNT(*), equal for non-null primary keys."
  ]
}
```