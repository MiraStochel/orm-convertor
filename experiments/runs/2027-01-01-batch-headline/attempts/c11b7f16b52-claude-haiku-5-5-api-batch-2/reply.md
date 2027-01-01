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

FILE: ShopOrder.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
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

    [Required]
    [Column("CustomerId")]
    public int CustomerId { get; set; }

    [Required]
    [Column("PlacedAt")]
    public DateTime PlacedAt { get; set; }

    [Required]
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

    [Required]
    [Column("ProductId")]
    public int ProductId { get; set; }

    [Required]
    [Column("Description")]
    public string Description { get; set; } = null!;

    [Required]
    [Column("Quantity")]
    public int Quantity { get; set; }

    [Required]
    [Column("UnitPrice")]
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

    [Required]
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

    [Required]
    [Column("UnitPrice")]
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

    [Required]
    [Column("FromProductId")]
    public int FromProductId { get; set; }

    [Required]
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
    public class FindResultRow
    {
        public int ProductId { get; set; }
        public int LineNumber { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal AveragePrice { get; set; }
    }

    private const string Sql = """
        SELECT a.ProductId AS ProductId, a.LineNumber AS LineNumber, a.UnitPrice AS UnitPrice, a.AveragePrice AS AveragePrice
        FROM (
            SELECT ol.ProductId AS ProductId, ol.LineNumber AS LineNumber, ol.UnitPrice AS UnitPrice,
                   CAST(AVG(ol.UnitPrice) OVER (PARTITION BY ol.ProductId) AS decimal(38,6)) AS AveragePrice
            FROM {{schema}}.ShopOrderLines AS ol
        ) AS a
        WHERE a.UnitPrice > a.AveragePrice
        """;

    public static IQueryable FindResult(DbContext ctx)
    {
        return ctx.Database.SqlQueryRaw<FindResultRow>(Sql);
    }
}
```

FILE: FindResult.sql | SqlQuery
```sql
SELECT a.ProductId AS ProductId, a.LineNumber AS LineNumber, a.UnitPrice AS UnitPrice, a.AveragePrice AS AveragePrice
FROM (
    SELECT ol.ProductId AS ProductId, ol.LineNumber AS LineNumber, ol.UnitPrice AS UnitPrice,
           CAST(AVG(ol.UnitPrice) OVER (PARTITION BY ol.ProductId) AS decimal(38,6)) AS AveragePrice
    FROM {{schema}}.ShopOrderLines AS ol
) AS a
WHERE a.UnitPrice > a.AveragePrice
```

REPORT:

```json
{
  "model": "Claude (Anthropic), large language model",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The Java IdClass helper classes (CustomerOrderId, OrderLineId, OrderLineAllocationId) are not translated; composite keys are declared with [PrimaryKey] on the entity classes, as the task requires.",
    "Java Integer maps to int for key and non-null columns and to int? for the nullable ParentDepartmentId; Java String maps to string (non-null, initialized with null!) for nullable=false columns and string? otherwise; boolean maps to bool; LocalDateTime maps to DateTime; BigDecimal maps to decimal.",
    "No precision or scale is declared on decimal properties, since the column types are not given. EF Core may log a default store-type warning for decimal properties; reads are not affected.",
    "ShopCustomer.CustomerId is the only identity key and uses DatabaseGeneratedOption.Identity, as the Java GenerationType.IDENTITY states. All other keys use DatabaseGeneratedOption.None, because the Java source declares no generation for them.",
    "Column names equal the property names in every entity, so [Column] repeats the Java column names explicitly.",
    "The Java nullable=false attributes map to [Required] on string and value-type properties; this matches the non-null columns.",
    "The JPQL window query is not expressible in EF Core LINQ, so it is written as SQL through SqlQueryRaw. The SQL is a derived table rather than a WITH clause, because EF Core wraps raw SQL in a subquery and T-SQL does not allow a WITH clause inside a subquery. The result is the same.",
    "The SQL text is duplicated in the FindResult.sql file and the C# constant; the C# code does not read the file at run time.",
    "The query result class FindResultRow is a nested public class of the static query class, not a class of an entity file, so the caller does not register it as an entity type.",
    "FindResult returns the non-generic IQueryable, as the task permits for a projection; the rows are FindResultRow objects, whose properties carry the names ProductId, LineNumber, UnitPrice and AveragePrice.",
    "The Hibernate cast to BigDecimal(38,6) is rendered as CAST(... AS decimal(38,6)); the window AVG over ShopOrderLines.UnitPrice partitioned by ProductId is computed on the same rows and with the same database rules as in the source.",
    "The class name FindResultQueries is used because a member cannot have the same name as its enclosing type in C#.",
    "The {{schema}} placeholder is written in the table attribute of every entity and in the SQL text, as the rules require."
  ]
}
```