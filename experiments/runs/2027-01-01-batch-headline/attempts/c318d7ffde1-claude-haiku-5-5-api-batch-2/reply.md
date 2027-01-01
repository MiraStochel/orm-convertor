FILE: ShopCustomer.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopCustomers", Schema = "{{schema}}")]
public class ShopCustomer
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("CustomerId")]
    public int CustomerId { get; set; }

    [Column("Name")]
    public string? Name { get; set; }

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
[PrimaryKey("CompanyId", "OrderId")]
public class ShopOrder
{
    [Column("CompanyId")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int CompanyId { get; set; }

    [Column("OrderId")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int OrderId { get; set; }

    [Column("CustomerId")]
    public int? CustomerId { get; set; }

    [Column("PlacedAt")]
    public DateTime? PlacedAt { get; set; }

    [Column("IsCancelled")]
    public bool IsCancelled { get; set; }
}
```

FILE: ShopOrderLine.cs | CSharpEntity
```csharp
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

    [Column("ProductId")]
    public int? ProductId { get; set; }

    [Column("Description")]
    public string? Description { get; set; }

    [Column("Quantity")]
    public int Quantity { get; set; }

    [Column("UnitPrice")]
    public decimal? UnitPrice { get; set; }
}
```

FILE: ShopOrderLineAllocation.cs | CSharpEntity
```csharp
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

    [Column("ProductName")]
    public string? ProductName { get; set; }

    [Column("Sku")]
    public string? Sku { get; set; }

    [Column("UnitPrice")]
    public decimal? UnitPrice { get; set; }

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

    [Column("Name")]
    public string? Name { get; set; }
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
    public int? FromProductId { get; set; }

    [Column("ToProductId")]
    public int? ToProductId { get; set; }
}
```

FILE: ShopFindResult.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[NotMapped]
public class ShopFindResult
{
    public int? PlacedYear { get; set; }

    public int CompanyId { get; set; }

    public int KeyAccount { get; set; }

    public int OrderCount { get; set; }
}
```

FILE: FindResult.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindResultMapper
{
    public static IQueryable FindResult(DbContext ctx)
    {
        return ctx.Database.SqlQueryRaw<ShopFindResult>(
            """
            SELECT YEAR(o.PlacedAt) AS PlacedYear, o.CompanyId AS CompanyId, CASE WHEN o.CustomerId = 1 THEN 1 ELSE 0 END AS KeyAccount, COUNT(*) AS OrderCount
            FROM {{schema}}.ShopOrders AS o
            WHERE o.CustomerId > 0
            GROUP BY YEAR(o.PlacedAt), o.CompanyId, CASE WHEN o.CustomerId = 1 THEN 1 ELSE 0 END
            """);
    }
}
```

FILE: FindResult.sql | SqlQuery
```sql
SELECT YEAR(o.PlacedAt) AS PlacedYear, o.CompanyId AS CompanyId, CASE WHEN o.CustomerId = 1 THEN 1 ELSE 0 END AS KeyAccount, COUNT(*) AS OrderCount
FROM {{schema}}.ShopOrders AS o
WHERE o.CustomerId > 0
GROUP BY YEAR(o.PlacedAt), o.CompanyId, CASE WHEN o.CustomerId = 1 THEN 1 ELSE 0 END
```

REPORT:

```json
{
  "model": "Claude (Anthropic)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Only ShopOrders is named in the input (by the findResult SQL). The other table names are assumed to be the class names with an 's' appended: ShopCustomers, ShopOrderLines, ShopOrderLineAllocations, ShopProducts, ShopDepartments, ShopProductLinks.",
    "Column names equal the Java field names, as the resultMaps of ShopMapper.xml state.",
    "Nullability: Java Integer, String and LocalDateTime map to nullable C# types (int?, string?, DateTime?); primitive int and boolean and all key columns map to non-nullable int and bool; BigDecimal maps to decimal?. Key columns are assumed NOT NULL in the database.",
    "Primary keys are not generated by the database (DatabaseGenerated None). Composite keys use [PrimaryKey] on the class, as required for a composite key.",
    "No navigation properties and no relationships are declared; the self-reference ParentDepartmentId and the other id columns are plain scalar columns.",
    "No column type, precision, scale or length is stated in the input, so no TypeName or MaxLength is set; the SQL Server defaults apply.",
    "The resultMaps of ShopMapper.xml are expressed by the mapping attributes of the entity classes; ShopMapper.xml contains no query of its own.",
    "findResult is translated as SqlQueryRaw with its SQL text verbatim (schema placeholder kept), so the generated SQL is the source SQL. The projection type is ShopFindResult, a [NotMapped] class in its own entity file, so it is not registered as an entity type; its properties are PlacedYear (int?, because YEAR of a NULL PlacedAt is NULL), CompanyId, KeyAccount and OrderCount.",
    "The source findResult declares resultType ShopOrder, but its rows carry the four projected fields, so the projection type is used instead of ShopOrder.",
    "The query method is named FindResult, as the query is named in the specification, and sits in the public static class FindResultMapper, which returns the non-generic IQueryable as the projection rule allows.",
    "The SQL text is repeated in FindResult.sql (role SqlQuery) and embedded in FindResult.cs; both carry the {{schema}} placeholder, to be replaced before compilation.",
    "The CASE expression in the SELECT and GROUP BY clauses is sent verbatim, so SQL Server groups by the same expressions as the source."
  ]
}
```