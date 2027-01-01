FILE: ShopCustomer.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopCustomers", Schema = "{{schema}}")]
public class ShopCustomer
{
    [Key]
    [Column("CustomerId")]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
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
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop;

[Table("ShopOrders", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId))]
public class ShopOrder
{
    [Column("CompanyId")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int CompanyId { get; set; }

    [Column("OrderId")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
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
    [Column("Description")]
    public string Description { get; set; } = null!;

    [Column("Quantity")]
    public int Quantity { get; set; }

    [Required]
    [Column("UnitPrice", TypeName = "decimal(19,2)")]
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
    [Column("ProductId")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int ProductId { get; set; }

    [Required]
    [Column("ProductName")]
    public string ProductName { get; set; } = null!;

    [Required]
    [Column("Sku")]
    public string Sku { get; set; } = null!;

    [Required]
    [Column("UnitPrice", TypeName = "decimal(19,2)")]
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
    [Column("DepartmentId")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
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
    [Column("LinkId")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int LinkId { get; set; }

    [Column("FromProductId")]
    public int FromProductId { get; set; }

    [Column("ToProductId")]
    public int ToProductId { get; set; }
}
```

FILE: FindResultRow.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[NotMapped]
public class FindResultRow
{
    public int ProductId { get; set; }

    public int LineNumber { get; set; }

    public decimal UnitPrice { get; set; }

    public decimal AveragePrice { get; set; }
}
```

FILE: FindResult.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindResultQuery
{
    public static IQueryable<FindResultRow> FindResult(DbContext ctx)
    {
        return ctx.Database.SqlQueryRaw<FindResultRow>(
            """
            SELECT a.ProductId AS ProductId, a.LineNumber AS LineNumber, a.UnitPrice AS UnitPrice, a.AveragePrice AS AveragePrice
            FROM (
                SELECT ol.ProductId AS ProductId, ol.LineNumber AS LineNumber, ol.UnitPrice AS UnitPrice,
                       CAST(AVG(ol.UnitPrice) OVER (PARTITION BY ol.ProductId) AS decimal(38,6)) AS AveragePrice
                FROM {{schema}}.ShopOrderLines AS ol
            ) AS a
            WHERE a.UnitPrice > a.AveragePrice
            """);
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
WHERE a.UnitPrice > a.AveragePrice;
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact version not reliably known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The {{schema}} placeholder is written as the schema of every table, in the Table attributes and in the SQL text, as required.",
    "The Java fields are mapped by their names; the C# properties keep the Java field names. Java Integer keys became int, and Java primitives became non-nullable value types.",
    "Java fields with nullable=false became non-nullable C# properties with [Required] on reference types; fields without nullable=false became nullable C# types (string?, int?).",
    "ShopCustomer.CustomerId is IDENTITY, so it is marked DatabaseGenerated.Identity. All other keys have no generation strategy in the input and are marked DatabaseGenerated.None, so EF Core adds no identity.",
    "The composite keys of ShopOrder, ShopOrderLine and ShopOrderLineAllocation are declared with [PrimaryKey] in the order of the Java @IdClass fields. The nested IdClass classes (CustomerOrderId, OrderLineId, OrderLineAllocationId) have no counterpart, because EF Core does not need them.",
    "The Java BigDecimal fields are mapped to decimal with TypeName decimal(19,2), the default numeric(19,2) of Hibernate. The real column precision is not known; it does not affect the returned values, because the comparison and the average run in SQL Server.",
    "The Java LocalDateTime field is mapped to DateTime, which SQL Server stores as datetime2 by default.",
    "The Java @Table and @Column names are kept, and the C# property names equal the column names, so no naming convention is needed.",
    "The window-function query cannot be written in LINQ, so it is expressed as raw SQL with ctx.Database.SqlQueryRaw<FindResultRow>, which is the EF Core 8+ method for unmapped result types.",
    "The JPQL common table expression was rewritten as an equivalent derived table, because EF Core wraps raw SQL as a subquery and SQL Server rejects WITH inside a derived table. The rows returned are the same.",
    "The result class FindResultRow is marked [NotMapped], so the caller does not register it as an entity type, and it lives in its own CSharpEntity file.",
    "The query class is named FindResultQuery, because a C# method cannot have the same name as its enclosing class. The query file is named FindResult.cs.",
    "The SQL text in the FindResult.sql file is the same statement as the string literal in the C# method.",
    "The Java nested classes and the IdClass annotations are not translated to C# entity classes; only the seven entity classes and the result class are produced."
  ]
}
```