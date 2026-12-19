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
    public string Name { get; set; } = string.Empty;

    [Column("Notes")]
    public string? Notes { get; set; }
}
```

FILE: ShopOrder.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop;

[Table("ShopOrders", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId))]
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

    [Column("PlacedAt")]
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

[Table("ShopOrderLines", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId), nameof(LineNumber))]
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
    [Column("Description")]
    public string Description { get; set; } = string.Empty;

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
    public string ProductName { get; set; } = string.Empty;

    [Required]
    [Column("Sku")]
    public string Sku { get; set; } = string.Empty;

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

    [Required]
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

FILE: FindAggregateOverTheWholeResult.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindAggregateOverTheWholeResultQuery
{
    public sealed class Row
    {
        public int Lines { get; set; }

        public int? Quantity { get; set; }
    }

    private const string Sql = """
        SELECT COUNT(*) AS [Lines], SUM([Quantity]) AS [Quantity]
        FROM [{{schema}}].[ShopOrderLines]
        WHERE [Quantity] > 5
        """;

    public static IQueryable<Row> FindAggregateOverTheWholeResult(DbContext ctx)
        => ctx.Database.SqlQueryRaw<Row>(Sql);
}
```

FILE: FindAggregateOverTheWholeResult.sql | SqlQuery
```sql
SELECT COUNT(*) AS [Lines], SUM([Quantity]) AS [Quantity]
FROM [{{schema}}].[ShopOrderLines]
WHERE [Quantity] > 5;
```

REPORT:
```json
{
  "model": "Claude (Anthropic); the exact model version is not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The JPQL aggregate query has no GROUP BY, so it always returns exactly one row (count 0 and sum NULL when no line matches). A LINQ GroupBy would return no row on an empty result, so the query is written as one SQL aggregate statement executed through SqlQueryRaw, and the same statement is also given as the SqlQuery file.",
    "Lines is mapped to int because SQL Server COUNT(*) returns int. Quantity is mapped to int? because SUM over int returns int and NULL when no row matches.",
    "The Row class is nested inside the static query class so that no extra public type appears outside the entity files.",
    "The schema placeholder is written as a bracketed identifier in the SQL text, [{{schema}}].[ShopOrderLines], in both the C# constant and the SQL file.",
    "The Quantity column is assumed to be an integer column in SQL Server, matching the Java int field.",
    "ShopCustomer.CustomerId is the only identity column, so it is the only key marked DatabaseGenerated Identity. All other keys are marked DatabaseGenerated None, because Java declares no generation strategy for them and EF Core would otherwise treat single integer keys as identity.",
    "The composite keys of ShopOrder, ShopOrderLine and ShopOrderLineAllocation are declared with the PrimaryKey attribute on the class. The Java IdClass nested classes have no counterpart and are not translated.",
    "Java Integer maps to int for keys and to int? for nullable columns. Java String maps to string, with string? for nullable columns and string with an empty default for required columns. Java BigDecimal maps to decimal, with no explicit SQL type, so EF Core's default decimal(18,2) applies to writes only. Java LocalDateTime maps to DateTime and boolean maps to bool.",
    "Java property and field names are kept as the C# property names, as the input has them.",
    "The Java nullable=false constraints are expressed through the Required attribute on string properties. Non-nullable value types are required by convention and carry no attribute."
  ]
}
```