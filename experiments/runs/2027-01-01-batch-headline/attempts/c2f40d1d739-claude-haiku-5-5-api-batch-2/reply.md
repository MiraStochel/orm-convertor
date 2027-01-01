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
[PrimaryKey(nameof(CompanyId), nameof(OrderId))]
public class ShopOrder
{
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int CompanyId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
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
[PrimaryKey(nameof(CompanyId), nameof(OrderId), nameof(LineNumber))]
public class ShopOrderLine
{
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int CompanyId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int OrderId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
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
[PrimaryKey(nameof(CompanyId), nameof(OrderId), nameof(LineNumber), nameof(AllocationId))]
public class ShopOrderLineAllocation
{
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int CompanyId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int OrderId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int LineNumber { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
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

FILE: FindResult.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindResultQuery
{
    private const string FindResultSql =
        @"SELECT ol.[ProductId] AS [ProductId], STRING_AGG(ol.[Description], '; ') WITHIN GROUP (ORDER BY ol.[LineNumber] ASC) AS [Descriptions] FROM [{{schema}}].[ShopOrderLines] AS ol WHERE ol.[Quantity] > 1 GROUP BY ol.[ProductId]";

    public static IQueryable FindResult(DbContext ctx)
    {
        return ctx.Database.SqlQueryRaw<FindResultRow>(FindResultSql);
    }

    public sealed class FindResultRow
    {
        public int ProductId { get; set; }

        public string Descriptions { get; set; } = string.Empty;
    }
}
```

FILE: FindResult.sql | SqlQuery
```sql
SELECT ol.[ProductId] AS [ProductId], STRING_AGG(ol.[Description], '; ') WITHIN GROUP (ORDER BY ol.[LineNumber] ASC) AS [Descriptions] FROM [{{schema}}].[ShopOrderLines] AS ol WHERE ol.[Quantity] > 1 GROUP BY ol.[ProductId]
```

REPORT:
```json
{
  "model": "Claude (Anthropic large language model; exact version not stated by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "All tables are mapped with [Table(..., Schema = \"{{schema}}\")]; no navigation properties are declared, so no relationships are configured and the foreign keys of the database are left to the database.",
    "Composite keys use [PrimaryKey] on the class; the Java nested CustomerOrderId, OrderLineId and OrderLineAllocationId classes are not translated because EF Core needs no key class.",
    "Every non-identity key property carries DatabaseGenerated(None) so that EF Core does not assume identity on an integer key; only ShopCustomers.CustomerId is Identity, as in the DDL.",
    "Column types follow the DDL: DATETIME2(3) as datetime2(3), DECIMAL(18,4) as decimal(18,4), VARCHAR(32) as varchar(32); NVARCHAR lengths as MaxLength; nullable columns as nullable C# types.",
    "The Hibernate listagg(...) within group (order by LineNumber) is translated to STRING_AGG(...) WITHIN GROUP (ORDER BY LineNumber ASC) in T-SQL, executed through Database.SqlQueryRaw, so the ordering semantics are exactly those of the database; a SqlQuery file carries the same statement.",
    "The ordering is by LineNumber only, as in the source. Rows with equal LineNumber in different orders of the same product have no defined relative order in either the source or the translation; the comparison may see a different concatenation order for such ties.",
    "The query method is named FindResult and lives in the static class FindResultQuery, because a method cannot carry the name of its enclosing class. The projection class FindResultRow is a public nested class of that static class, so it is not an entity file class and is not registered as an entity type.",
    "The method returns the non-generic IQueryable, as the projection form of the specification allows; the runtime element type is FindResultQuery.FindResultRow.",
    "The SQL text is repeated in the C# constant and in the SqlQuery file; both use the placeholder {{schema}} for the table schema.",
    "The Java LocalDateTime maps to DateTime and the Java boolean to bool (SQL BIT); the Java BigDecimal maps to decimal; the Java Integer and int fields map to int, and nullable Integer columns to int?.",
    "Property names keep the spelling of the Java fields (for example CustomerId, ProductName), and no column renaming is needed because the column names equal the property names.",
    "The nullable-reference-type defaults are string.Empty for non-nullable string columns and string? for nullable ones; no value converter, naming convention or fluent configuration is used."
  ]
}
```